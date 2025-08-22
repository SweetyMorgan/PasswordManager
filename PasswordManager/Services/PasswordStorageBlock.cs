using System;
using System.Collections.Generic;
using System.IO;

namespace PasswordManager.Services
{
    public static class PasswordStorageBlock
    {
        private const int HashIdLength = 32;
        private const int OffsetLength = 8;
        private const int SizeLength = 4;

        private const int HeaderSize = 4 + 4;

        public static byte[] Serialize(List<(string hashId, byte[] data)> records)
        {
            int recordCount = records.Count;
            int indexSize = HeaderSize + recordCount * (HashIdLength + OffsetLength + SizeLength);

            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);

            bw.Write(1); // версия
            bw.Write(recordCount);

            long offset = indexSize;

            foreach (var (hashId, data) in records)
            {
                var idBytes = Convert.FromBase64String(hashId);
                if (idBytes.Length != HashIdLength)
                    throw new InvalidDataException("Некорректная длина hashId.");

                bw.Write(idBytes);
                bw.Write(offset);
                bw.Write(data.Length);

                offset += data.Length;
            }

            foreach (var (_, data) in records)
            {
                bw.Write(data);
            }

            bw.Flush();
            return ms.ToArray();
        }

        public static List<(string hashId, long offset, int size)> ParseIndex(byte[] block)
        {
            using var ms = new MemoryStream(block);
            using var br = new BinaryReader(ms);

            int version = br.ReadInt32();
            if (version != 1)
                throw new InvalidDataException($"Неподдерживаемая версия формата: {version}");

            int recordCount = br.ReadInt32();

            var entries = new List<(string, long, int)>(recordCount);

            for (int i = 0; i < recordCount; i++)
            {
                var idBytes = br.ReadBytes(HashIdLength);
                if (idBytes.Length != HashIdLength)
                    throw new InvalidDataException($"Недостаточно байт для hashId записи {i}");

                string hashId = Convert.ToBase64String(idBytes);

                long offset = br.ReadInt64();
                int size = br.ReadInt32();

                entries.Add((hashId, offset, size));
            }

            return entries;
        }

        public static List<(string hashId, byte[] data)> ParseRecords(byte[] block)
        {
            var result = new List<(string hashId, byte[] data)>();

            var indexEntries = ParseIndex(block);

            using var ms = new MemoryStream(block);
            using var br = new BinaryReader(ms);

            foreach (var (hashId, offset, size) in indexEntries)
            {
                if (offset < 0 || offset + size > ms.Length)
                    throw new InvalidDataException($"Неверные параметры записи: offset={offset}, size={size}, длина блока={ms.Length}");

                ms.Seek(offset, SeekOrigin.Begin);
                var data = br.ReadBytes(size);
                if (data.Length != size)
                    throw new InvalidDataException($"Недостаточно байт для данных записи {hashId}");

                result.Add((hashId, data));
            }
            return result;
        }
    }
}
