using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PasswordManager.Models;

namespace PasswordManager.Services
{
    public class EncryptedPasswordDataFormatter
    {
        private const int NonceSize = 12;
        private const int TagSize = 16;

        public byte[] Serialize(EncryptedPasswordData data)
        {
            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            void WriteBytes(byte[] bytes)
            {
                bw.Write(bytes.Length);
                bw.Write(bytes);
            }

            WriteBytes(data.EncryptedPasswordKey);
            WriteBytes(data.PasswordKeyNonce);
            WriteBytes(data.PasswordKeyTag);
            WriteBytes(data.EncryptedPassword);
            WriteBytes(data.PasswordNonce);
            WriteBytes(data.PasswordTag);

            return ms.ToArray();
        }

        public EncryptedPasswordData Deserialize(byte[] bytes)
        {
            using var ms = new MemoryStream(bytes);
            using var br = new BinaryReader(ms);

            byte[] ReadBytes() => br.ReadBytes(br.ReadInt32());

            return new EncryptedPasswordData
            {
                EncryptedPasswordKey = ReadBytes(),
                PasswordKeyNonce = ReadBytes(),
                PasswordKeyTag = ReadBytes(),
                EncryptedPassword = ReadBytes(),
                PasswordNonce = ReadBytes(),
                PasswordTag = ReadBytes()
            };
        }

        public (byte[] nonce, byte[] tag, byte[] ciphertext) SplitEncryptedData(byte[] encryptedData)
        {
            if (encryptedData.Length < NonceSize + TagSize)
                throw new InvalidDataException("Encrypted data too short.");

            var nonce = new byte[NonceSize];
            var tag = new byte[TagSize];
            var ciphertext = new byte[encryptedData.Length - NonceSize - TagSize];

            Array.Copy(encryptedData, 0, nonce, 0, NonceSize);
            Array.Copy(encryptedData, NonceSize, tag, 0, TagSize);
            Array.Copy(encryptedData, NonceSize + TagSize, ciphertext, 0, ciphertext.Length);

            return (nonce, tag, ciphertext);
        }

        public byte[] CombineEncryptedData(byte[] nonce, byte[] tag, byte[] ciphertext)
        {
            using var ms = new MemoryStream();
            ms.Write(nonce, 0, nonce.Length);
            ms.Write(tag, 0, tag.Length);
            ms.Write(ciphertext, 0, ciphertext.Length);
            return ms.ToArray();
        }
    }
}
