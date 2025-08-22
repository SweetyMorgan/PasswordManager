using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Models
{
    public class EncryptedPasswordData
    {
        public byte[] EncryptedPasswordKey { get; set; } = null!;
        public byte[] PasswordKeyNonce { get; set; } = null!;
        public byte[] PasswordKeyTag { get; set; } = null!;
        public byte[] EncryptedPassword { get; set; } = null!;
        public byte[] PasswordNonce { get; set; } = null!;
        public byte[] PasswordTag { get; set; } = null!;
    }
}
