namespace MNR_RT_Extractor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter file path: ");
            var input = Console.ReadLine();
            //var input = "C:\\Users\\User\\Downloads\\wad_game_all.hdr";

            if (input == null)
            {
                Console.WriteLine("Input is invalid.");
                return;
            }

            var folderPath = Path.GetDirectoryName(input);

            if (folderPath == null)
            {
                Console.WriteLine("Invalid folder path.");
                return;
            }

            var filePath = Path.Combine(folderPath, Path.GetFileNameWithoutExtension(input));

            if (filePath == null || folderPath == null || !File.Exists($"{filePath}.hdr") || !File.Exists($"{filePath}.dat"))
            {
                Console.WriteLine("Invalid file path or one or more files do not exist.");
                return;
            }

            var basePath = Path.Combine(folderPath, "out");
            var currentPath = basePath;

            Directory.CreateDirectory(basePath);

            using (var hdrFs = File.OpenRead($"{filePath}.hdr"))
            using (var datFs = File.OpenRead($"{filePath}.dat"))
            using (var hdrReader = new BinaryReader(hdrFs))
            {
                hdrReader.ReadBytes(4);
                var fileNameTableOffset = hdrReader.ReadInt32();

                while (hdrFs.Position < fileNameTableOffset)
                {
                    var nameOffset = fileNameTableOffset + hdrReader.ReadInt32();
                    var size = hdrReader.ReadInt32();
                    var offset = hdrReader.ReadInt32();
                    hdrReader.ReadBytes(4);
                    var pathId = hdrReader.ReadInt32();   // Not sure
                    var fileId = hdrReader.ReadInt32();         // Not sure
                    hdrReader.ReadBytes(8);

                    var currentPos = hdrFs.Position;
                    hdrFs.Seek(nameOffset, SeekOrigin.Begin);
                    var name = ReadNullTerminatedString(hdrReader);
                    hdrFs.Seek(currentPos, SeekOrigin.Begin);

                    if (pathId == -1)
                    {
                        using (var outputFs = File.Create(Path.Combine(folderPath, "out", name)))
                        {
                            datFs.Seek(offset, SeekOrigin.Begin);
                            CopyStream(datFs, outputFs, size);

                            Console.WriteLine($"Extracted: {name}");
                        }
                    }
                    else
                    {
                        //// Assume its a directory
                        //currentPath = Path.Combine(basePath, name);
                        //Directory.CreateDirectory(currentPath);
                    }
                }
            }
        }

        static string ReadNullTerminatedString(BinaryReader reader)
        {
            var bytes = new List<byte>();
            byte b;
            while ((b = reader.ReadByte()) != 0)
            {
                bytes.Add(b);
            }
            return System.Text.Encoding.UTF8.GetString(bytes.ToArray());
        }

        static void CopyStream(Stream input, Stream output, int bytes)
        {
            byte[] buffer = new byte[32768];
            int read;
            while (bytes > 0 &&
                   (read = input.Read(buffer, 0, Math.Min(buffer.Length, bytes))) > 0)
            {
                output.Write(buffer, 0, read);
                bytes -= read;
            }
        }
    }
}
