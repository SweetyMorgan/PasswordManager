using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.Extensions
{
    public static class SecurityExtensions
    {
        public static void SecureClear(this byte[]? array)
        {
            if (array == null) return;

            // Обнуляем каждый байт
            for (int i = 0; i < array.Length; i++)
                array[i] = 0;
        }

        public static unsafe void SecureClear(this string? str)
        {
            if (string.IsNullOrEmpty(str))
                return;

            fixed (char* ptr = str)
            {
                for (int i = 0; i < str.Length; i++)
                    ptr[i] = '\0';
            }
        }
    }

}
