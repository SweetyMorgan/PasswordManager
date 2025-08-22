using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Services
{
    public static class PassCombiner
    {
        public static byte[] Combine(byte[] accountSalt, byte[] mappingSalt, byte[] passwordSalt)
        {
            var combinedSalt = CombineSalts(accountSalt, mappingSalt, passwordSalt);
            return combinedSalt;
        }

        private static byte[] CombineSalts(params byte[][] salts)
        {
            int length = salts.Sum(x => x.Length);
            var combined = new byte[length];
            int offset = 0;
            foreach (var salt in salts)
            {
                Buffer.BlockCopy(salt, 0, combined, offset, salt.Length);
                offset += salt.Length;
            }
            return combined;
        }
    }

}
