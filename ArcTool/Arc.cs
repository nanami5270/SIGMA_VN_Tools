using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcTool
{
    public class Arc
    {
        private readonly static byte[] Signature = Encoding.ASCII.GetBytes("KLZ5");

        public static void Extract(string filePath, string outputPath, Encoding encoding)
        {
            using var reader = new BinaryReader(File.OpenRead(filePath));

            var signature = reader.ReadBytes(Signature.Length);

            if (!signature.SequenceEqual(Signature))
            {
                throw new Exception("This is not a valid KLZ file.");
            }

            var count = reader.ReadInt32();
            var size = reader.ReadInt32();

            if (count < 0 || size != reader.BaseStream.Length)
            {
                throw new Exception("This is not a valid KLZ file.");
            }

            reader.ReadInt32(); // Zero

            var entries = new List<Entry>(count);

            for (var i = 0; i < count; i++)
            {
                var buffer = reader.ReadBytes(32)
                    .TakeWhile(x => x != 0)
                    .ToArray();

                var entry = new Entry();

                entry.Name = encoding.GetString(buffer);
                entry.CompressedLength = reader.ReadInt32();
                entry.UncompressedLength = reader.ReadInt32();
                entry.Type = reader.ReadInt32();
                entry.Position = reader.ReadInt32();
                entry.Reserved = reader.ReadInt32();

                entries.Add(entry);
            }

            var dataPos = reader.BaseStream.Position;

            foreach (var entry in entries)
            {
                Console.WriteLine("Extract {0}", entry.Name);

                reader.BaseStream.Position = dataPos + entry.Position;

                var entryPath = Path.Combine(outputPath, entry.Name);
                var entryDir = Path.GetDirectoryName(entryPath) ?? string.Empty;

                Directory.CreateDirectory(entryDir);

                switch (entry.Type)
                {
                    case 0:
                    {
                        var data = reader.ReadBytes(entry.CompressedLength);
                        File.WriteAllBytes(entryPath, data);
                        break;
                    }
                    case 1:
                    {
                        var buffer = reader.ReadBytes(entry.CompressedLength);
                        var lz = new LZSS();
                        var data = lz.Decompress(buffer, 0, buffer.Length);
                        File.WriteAllBytes(entryPath, data);
                        break;
                    }
                    case 2:
                    {
                        var data = reader.ReadBytes(entry.CompressedLength);

                        for (var i = 1; i < data.Length; i++)
                        {
                            data[i] ^= data[i - 1];
                        }

                        File.WriteAllBytes(entryPath, data);

                        break;
                    }
                    case 3:
                    {
                        throw new NotImplementedException();
                    }
                    default:
                    {
                        throw new Exception("Unsupported compression type.");
                    }
                }
            }

            reader.Close();
        }

        public static void Create(string filePath, string rootPath, Encoding encoding)
        {
            // Find file to create

            var files = Directory.GetFiles(rootPath, "*", SearchOption.AllDirectories);

            // Create entries

            var entries = new List<Entry>(files.Length);

            foreach (var path in files)
            {
                var entry = new Entry
                {
                    Path = path,
                    Name = Path.GetRelativePath(rootPath, path)
                };

                if (encoding.GetByteCount(entry.Name) > 31)
                {
                    throw new Exception($"The file name [{entry.Name}] is too long.");
                }

                entries.Add(entry);
            }

            // Create

            using var fileWriter = new BinaryWriter(File.Create(filePath));

            // Write header

            fileWriter.Write(Signature);
            fileWriter.Write(entries.Count);
            fileWriter.Write(0);
            fileWriter.Write(0);

            // Write index

            foreach (var entry in entries)
            {
                entry.IndexPosition = Convert.ToInt32(fileWriter.BaseStream.Position);

                var buffer = new byte[32];
                var name = encoding.GetBytes(entry.Name);
                Array.Copy(name, buffer, name.Length);

                fileWriter.Write(buffer);
                fileWriter.Write(0);
                fileWriter.Write(0);
                fileWriter.Write(0);
                fileWriter.Write(0);
                fileWriter.Write(0);
            }

            // Write data

            var dataPos = fileWriter.BaseStream.Position;

            foreach (var entry in entries)
            {
                Console.WriteLine("Add {0}", entry.Name);

                var buffer = File.ReadAllBytes(entry.Path);

                var lz = new LZSS();
                var data = lz.Compress(buffer, 0, buffer.Length);

                entry.CompressedLength = data.Length;
                entry.UncompressedLength = buffer.Length;
                entry.Type = 1;
                entry.Position = Convert.ToInt32(fileWriter.BaseStream.Position - dataPos);

                fileWriter.Write(data);
            }

            // Update index

            foreach (var entry in entries)
            {
                fileWriter.BaseStream.Position = entry.IndexPosition + 32;

                fileWriter.Write(entry.CompressedLength);
                fileWriter.Write(entry.UncompressedLength);
                fileWriter.Write(entry.Type);
                fileWriter.Write(entry.Position);
            }

            // Update header

            fileWriter.BaseStream.Position = 8;
            fileWriter.Write(Convert.ToInt32(fileWriter.BaseStream.Length));

            // Finish

            fileWriter.Flush();
            fileWriter.Close();
        }

        class Entry
        {
            public string Path { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public int CompressedLength { get; set; }
            public int UncompressedLength { get; set; }
            public int Type { get; set; }
            public int Position { get; set; }
            public int Reserved { get; set; }
            public int IndexPosition { get; set; }
        }
    }
}
