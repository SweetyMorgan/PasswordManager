using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Extensions
{
    public static class SecureStringExtensions
    {
        public static nint DecryptToHGlobal(this SecureString src)
        {
            if (src == null || src.Length == 0) throw new ArgumentNullException(nameof(src));
            return Marshal.SecureStringToBSTR(src);
        }
    }

}
