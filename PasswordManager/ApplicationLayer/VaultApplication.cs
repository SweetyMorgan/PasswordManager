using PasswordManager.ApplicationLayer.Interfaces;
using PasswordManager.Models;
using PasswordManager.Services;
using PasswordManager.Services.Interfaces;
using System.IO;
using System.Security;

public class VaultApplication : IVaultApplication
{
    private readonly object _syncLock = new();

    private List<Account>? _cachedAccounts;
    private bool _passwordIndexLoaded = false;

    private readonly IAccountStorageService _accountStorageService;
    private readonly IPasswordStorageService _passwordStorageService;
    private readonly IMappingService _mappingService;
    private readonly IPasswordGenerator _passwordGenerator;
    private readonly IClipboardService _clipboardService;
    private readonly IWindowStateService _windowStateService;
    private readonly ISession _session;

    public bool IsUnlocked => _session.IsUnlocked;
    public event EventHandler? SessionClosed;

    public VaultApplication(
        IAccountStorageService accountStorageService,
        IPasswordStorageService passwordStorageService,
        IMappingService mappingService,
        IPasswordGenerator passwordGenerator,
        IClipboardService clipboardService,
        IWindowStateService windowStateService,
        ISession session)
    {
        _accountStorageService = accountStorageService ?? throw new ArgumentNullException(nameof(accountStorageService));
        _passwordStorageService = passwordStorageService ?? throw new ArgumentNullException(nameof(passwordStorageService));
        _mappingService = mappingService ?? throw new ArgumentNullException(nameof(mappingService));
        _passwordGenerator = passwordGenerator ?? throw new ArgumentNullException(nameof(passwordGenerator));
        _clipboardService = clipboardService ?? throw new ArgumentNullException(nameof(clipboardService));
        _windowStateService = windowStateService ?? throw new ArgumentNullException(nameof(windowStateService));
        _session = session ?? throw new ArgumentNullException(nameof(session));

        _session.SessionExpired += OnSessionClosed;
    }

    public bool CheckAccounts()
    {
        return _accountStorageService.Exists();
    }
    public bool WindowMinimized()
    {
        return _windowStateService.IsMainWindowMinimized;
    }

    public bool WindowDialogOpen()
    {
        return _windowStateService.IsModalDialogOpen;
    }

    public async Task ClearVault()
    {
        await _accountStorageService.Clear();
        await _mappingService.Clear();
        await _passwordStorageService.Clear();
        LockSession();
    }
    public async Task<List<Account>> LoadAccountsAsync()
    {
        if (!IsUnlocked)
            throw new InvalidOperationException("Сессия не разблокирована.");

        lock (_syncLock)
        {
            if (_cachedAccounts != null)
                return _cachedAccounts;
        }

        var accounts = await _accountStorageService.LoadAccountsAsync(GetSessionKeyOrThrow());

        lock (_syncLock)
        {
            _cachedAccounts = accounts;
        }

        return accounts;
    }

    public async Task<bool> UnlockSessionAsync(SecureString masterPassword)
    {
        if (masterPassword == null) throw new ArgumentNullException(nameof(masterPassword));

        try
        {
            var encryptedVault = await _accountStorageService.LoadEncryptedBytesAsync();
            var unlocked = await _session.TryUnlockAsync(masterPassword, encryptedVault);

            if (unlocked)
                await InitializeUnlockedSessionAsync();

            return unlocked;
        }
        catch (FileNotFoundException)
        {
            var createdVault = await _accountStorageService.CreateEmptyVaultAsync(masterPassword);
            var unlocked = await _session.TryUnlockAsync(masterPassword, createdVault);

            if (unlocked)
                await InitializeUnlockedSessionAsync();

            return unlocked;
        }
        catch
        {
            return false;
        }
    }

    private async Task InitializeUnlockedSessionAsync()
    {
        lock (_syncLock)
        {
            _cachedAccounts = null;
            _passwordIndexLoaded = false;
        }

        var key = GetSessionKeyOrThrow();
        var accounts = await _accountStorageService.LoadAccountsAsync(key);
        lock (_syncLock)
        {
            _cachedAccounts = accounts;
        }

        await _mappingService.LoadAsync(key);
    }

    public void LockSession()
    {
        _session.Lock();

        lock (_syncLock)
        {
            _cachedAccounts = null;
            _passwordIndexLoaded = false;
        }

        OnSessionClosed();
    }

    public async Task SaveAccountsAsync(List<Account> accounts)
    {
        var key = GetSessionKeyOrThrow();
        await _accountStorageService.SaveAccountsAsync(accounts, key);

        lock (_syncLock)
        {
            _cachedAccounts = accounts;
        }

        _session.Touch();
    }

    public async Task<SecureString?> GetPasswordAsync(Account account)
    {
        if (!IsUnlocked)
            throw new InvalidOperationException("Сессия не разблокирована или пользователь не авторизован.");

        var passwordHash = _mappingService.GetPasswordHashId(account.ComputeHash());

        var combinedSalt = await GetCombinedSaltAsync();

        if (!_passwordIndexLoaded)
        {
            await _passwordStorageService.LoadIndexAsync(GetSessionKeyOrThrow(), combinedSalt);

            lock (_syncLock)
            {
                _passwordIndexLoaded = true;
            }
        }

        _session.Touch();

        return await _passwordStorageService.GetPasswordAsync(passwordHash, GetSessionKeyOrThrow(), combinedSalt);
    }

    public async Task SavePasswordAsync(Account account, SecureString password)
    {
        if (!IsUnlocked)
            throw new InvalidOperationException("Сессия не разблокирована или пользователь не авторизован.");

        var passwordHash = _mappingService.GetPasswordHashId(account.ComputeHash());
        var combinedSalt = await GetCombinedSaltAsync();

        await _passwordStorageService.SaveOrUpdatePasswordAsync(passwordHash, password, GetSessionKeyOrThrow(), combinedSalt);

        lock (_syncLock)
        {
            _passwordIndexLoaded = false;
        }

        _session.Touch();
    }

    public async Task ChangeMasterPasswordAsync(SecureString oldPassword, SecureString newPassword)
    {
        if (oldPassword == null) throw new ArgumentNullException(nameof(oldPassword));
        if (newPassword == null) throw new ArgumentNullException(nameof(newPassword));

        await _accountStorageService.ChangeMasterPasswordAsync(oldPassword, newPassword);

        if (IsUnlocked)
            _session.Touch();
    }

    public Task CopyToClipboard(SecureString secureString)
    {
        if (!IsUnlocked)
            throw new InvalidOperationException("Сессия заблокирована");

        _session.Touch();

        return _clipboardService.CopyAsync(secureString);

    }

    public byte[] GetSessionKeyOrThrow()
    {
        var key = _session.GetKey();
        if (key == null)
            throw new InvalidOperationException("Сессия не разблокирована.");

        return key;
    }

    public SecureString GeneratePassword()
    {
        var plain = _passwordGenerator.Generate();

        var secure = new SecureString();
        foreach (char c in plain)
            secure.AppendChar(c);

        secure.MakeReadOnly();

        ClearString(plain);

        return secure;
    }

    private async Task<byte[]> GetCombinedSaltAsync()
    {
        var accountSalt = await _accountStorageService.GetSaltAsync();
        var mappingSalt = await _mappingService.GetSaltAsync();
        var passwordSalt = await _passwordStorageService.GetSaltAsync();

        return PassCombiner.Combine(accountSalt, mappingSalt, passwordSalt);
    }

    private unsafe void ClearString(string data)
    {
        fixed (char* ptr = data)
        {
            for (int i = 0; i < data.Length; i++)
                ptr[i] = '\0';
        }
    }

    public virtual void OnSessionClosed()
    {
        SessionClosed?.Invoke(this, EventArgs.Empty);
    }
}
