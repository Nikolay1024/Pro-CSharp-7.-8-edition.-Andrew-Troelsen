using CarLibrary;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace IOApp
{
    class Program
    {
        static void Main()
        {
            Directory.CreateDirectory("FileInfo");
            Console.WriteLine("=> Работа с классом FileInfo");
            // Возвращают FileStream.
            FileInfoCreate();
            FileInfoCreateWithUsing();
            FileInfoOpenWrite();
            FileInfoOpenRead();
            FileInfoOpen();
            // Возвращают StreamWriter.
            FileInfoCreateText();
            FileInfoAppendText();
            // Возвращают StreamReader.
            FileInfoOpenText();
            Console.ReadKey();

            Console.WriteLine("=> Работа с классом File");
            Directory.CreateDirectory("File");
            FileWriteAllBytes();
            FileReadAllBytes();
            FileWriteAllLines();
            FileReadAllLines();
            FileWriteAllText();
            FileReadAllText();
            Console.ReadKey();

            Directory.CreateDirectory("Stream");
            FileStream();
            MemoryStream();
            Directory.CreateDirectory("TextWriterReader");
            StreamWriterReader();
            StringWriterReader();
            Directory.CreateDirectory("Object");
            BinaryWriterReader();
            Console.ReadKey();
        }

        static void FileInfoCreate()
        {
            // Создает новый файл. Если файл уже существует, он будет перезаписан (FileMode.Create). 
            // Данные можно записать в файл и прочитать из файла (FileAccess.ReadWrite).
            // Все пользователи имеют доступ к чтению и записи в файл (FileShare.ReadWrite).
            FileInfo file = new FileInfo(@"FileInfo\Create.txt");
            FileStream fs = file.Create();
            // Использовать объект FileStream...
            // Закрыть файловый поток.
            fs.Close();
        }
        static void FileInfoCreateWithUsing()
        {
            // Определение блока using для типов файлового ввода-вывода.
            FileInfo file = new FileInfo(@"FileInfo\CreateWithUsing.txt");
            using (FileStream fs = file.Create())
            {
                // Использовать объект FileStream...
            }
        }
        static void FileInfoOpenWrite()
        {
            // Получить объект FileStream с правами только для записи.
            FileInfo file = new FileInfo(@"FileInfo\OpenWrite.txt");
            using (FileStream fs = file.OpenWrite())
            {
                // Использовать объект FileStream...
            }
        }
        static void FileInfoOpenRead()
        {
            // Получить объект FileStream с правами только для чтения.
            FileInfo file = new FileInfo(@"FileInfo\OpenRead.txt");
            file.Create().Close();
            using (FileStream fs = file.OpenRead())
            {
                // Использовать объект FileStream...
            }
        }
        static void FileInfoOpen()
        {
            // Создать новый файл посредством Open().
            FileInfo file = new FileInfo(@"FileInfo\Open.txt");
            using (FileStream fs = file.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            {
                // Использовать объект FileStream...
            }
        }
        static void FileInfoCreateText()
        {
            // Получить объект StreamWriter для записи символьных данных в файл.
            FileInfo file = new FileInfo(@"FileInfo\CreateText.txt");
            using (StreamWriter sr = file.CreateText())
            {
                // Использовать объект StreamWriter...
            }
        }
        static void FileInfoAppendText()
        {
            // Получить объект StreamWriter для записи символьных данных в конец файла.
            FileInfo file = new FileInfo(@"FileInfo\AppendText.txt");
            using (StreamWriter sr = file.AppendText())
            {
                // Использовать объект StreamWriter...
            }
        }
        static void FileInfoOpenText()
        {
            // Получить объект StreamReader для чтения символьных данных из файла.
            FileInfo file = new FileInfo(@"FileInfo\OpenText.txt");
            file.Create().Close();
            using (StreamReader sr = file.OpenText())
            {
                // Использовать объект StreamReader...
            }
        }

        static void FileWriteAllBytes()
        {
            byte[] bytes = Encoding.Unicode.GetBytes("Write\nAll\nBytes\n");
            // Пишет массив байт в файл.
            File.WriteAllBytes(@"File\WriteReadAllBytes.txt", bytes);
        }
        static void FileReadAllBytes()
        {
            // Читает массив байт из файла.
            byte[] bytes = File.ReadAllBytes(@"File\WriteReadAllBytes.txt");
            string str = Encoding.Unicode.GetString(bytes);
            Console.WriteLine(str);
        }
        static void FileWriteAllLines()
        {
            var strings = new string[] { "Write", "All", "Lines" };
            // Пишет массив строк в файл.
            File.WriteAllLines(@"File\WriteReadAllLines.txt", strings);
        }
        static void FileReadAllLines()
        {
            // Читает массив строк из файла.
            string[] strings = File.ReadAllLines(@"File\WriteReadAllLines.txt");
            foreach (string str in strings)
                Console.WriteLine(str);
            Console.WriteLine();
        }
        static void FileWriteAllText()
        {
            string str = "Write\nAll\nText\n";
            // Пишет строку в файл.
            File.WriteAllText(@"File\WriteReadAllText.txt", str);
        }
        static void FileReadAllText()
        {
            // Читает строку из файла.
            string str = File.ReadAllText(@"File\WriteReadAllText.txt");
            Console.WriteLine(str);
        }

        static void FileStream()
        {
            Console.WriteLine("=> Работа с классом FileStream");
            // Получить объект FileStream.
            var fileInfo = new FileInfo(@"Stream\FileStream.txt");
            using (FileStream fileStream = fileInfo.Create())
            {
                string str = "Строка1";
                Console.WriteLine("Исходное сообщение: {0}", str);

                // Закодировать строку в byte[].
                byte[] strAsByteArray = Encoding.Unicode.GetBytes(str);
                // Записать byte[] в файл.
                fileStream.Write(strAsByteArray, 0, strAsByteArray.Length);

                // Сбросить внутреннюю позицию потока.
                fileStream.Position = 0;

                byte[] bytesFromFile = new byte[strAsByteArray.Length];
                // Прочитать byte[] из файла.
                fileStream.Read(bytesFromFile, 0, strAsByteArray.Length);
                Console.Write("Ваше сообщение как массив байтов: ");
                Console.WriteLine(string.Join(" ", bytesFromFile));

                Console.Write("Декодированное сообщение: ");
                // Декодировать строку из byte[].
                Console.WriteLine(Encoding.Unicode.GetString(bytesFromFile));
            }
            Console.WriteLine();
        }
        static void MemoryStream()
        {
            Console.WriteLine("=> Работа с классом MemoryStream");
            // Получить объект MemoryStream.
            using (var memoryStream = new MemoryStream(100))
            {
                string str = "Строка1";
                Console.WriteLine("Исходное сообщение: {0}", str);

                // Закодировать строку в byte[].
                byte[] strAsByteArray = Encoding.Unicode.GetBytes(str);
                // Записать byte[] во внутренний объект MemoryStream, которым является byte[].
                memoryStream.Write(strAsByteArray, 0, strAsByteArray.Length);

                // Сбросить внутреннюю позицию потока.
                memoryStream.Position = 0;

                byte[] bytesFromMemory = new byte[strAsByteArray.Length];
                // Прочитать byte[] из MemoryStream.
                memoryStream.Read(bytesFromMemory, 0, strAsByteArray.Length);
                Console.Write("Ваше сообщение как массив байтов: ");
                Console.WriteLine(string.Join(" ", bytesFromMemory));

                Console.Write("Декодированное сообщение: ");
                // Декодировать строку из byte[].
                Console.WriteLine(Encoding.Unicode.GetString(bytesFromMemory));
            }
            Console.WriteLine();
        }
        static void StreamWriterReader()
        {
            Console.WriteLine("=> Работа с классами StreamWriter и StreamReader");
            var file = new FileInfo(@"TextWriterReader/StreamWriterReader1.txt");
            // Создать объект StreamWriter и записать символьные данные в файл.
            using (StreamWriter streamWriter = file.CreateText())
            {
                streamWriter.WriteLine("Числа:");
                streamWriter.Write(string.Join(" ", Enumerable.Range(0, 10)));
                streamWriter.Write(streamWriter.NewLine);
            }
            // Создать объект StreamReader и прочитать символьные данные из файла.
            using (StreamReader streamReader = file.OpenText())
            {
                string str = string.Empty;
                while ((str = streamReader.ReadLine()) != null)
                    Console.WriteLine(str);
            }

            string fileName = @"TextWriterReader/StreamWriterReader2.txt";
            // Создать объект StreamWriter и записать символьные данные в файл.
            using (var streamWriter = new StreamWriter(fileName))
            {
                streamWriter.WriteLine("Числа:");
                streamWriter.Write(string.Join(" ", Enumerable.Range(10, 10)));
                streamWriter.Write(streamWriter.NewLine);
            }
            // Создать объект StreamReader и прочитать символьные данные из файла.
            using (var streamReader = new StreamReader(fileName))
            {
                string str = string.Empty;
                while ((str = streamReader.ReadLine()) != null)
                    Console.WriteLine(str);
            }
            Console.WriteLine();
        }
        static void StringWriterReader()
        {
            Console.WriteLine("=> Работа с классами StringWriter, StringReader и StringBuilder");
            var stringBuilder = new StringBuilder("Строка1\n");
            // Создать объект StringWriter и записать символьные данные во внутренний объект типа StringBuilder.
            using (var stringWriter = new StringWriter(stringBuilder))
            {
                Console.WriteLine("-> Записать данные в объект StringWriter");
                stringWriter.WriteLine("Строка2");
                Console.WriteLine("StringWriter =\n{0}", stringWriter);

                Console.WriteLine("-> Получить внутренний объект StringBuilder");
                stringBuilder = stringWriter.GetStringBuilder();
                stringBuilder.Insert(0, "Строка-1\n");
                Console.WriteLine("StringBuilder после Insert =\n{0}", stringBuilder);
                stringBuilder.Remove(17, 9);
                Console.WriteLine("StringBuilder после Remove =\n{0}", stringBuilder);

                Console.WriteLine("-> Вывести содержимое объекта StringWriter с использованием StringReader");
                using (var stringReader = new StringReader(stringWriter.ToString()))
                {
                    string str = null;
                    while ((str = stringReader.ReadLine()) != null)
                        Console.WriteLine(str);
                }
                Console.WriteLine();

                Console.WriteLine("-> Сериализовать объект с использованием StringWriter");
                var car = new Car("BMW", 300, 0);
                new XmlSerializer(typeof(Car)).Serialize(stringWriter, car);
                Console.WriteLine("StringWriter =\n{0}", stringWriter);
                Console.WriteLine();
            }
        }
        static void BinaryWriterReader()
        {
            Console.WriteLine("=> Работа с классами BinaryWriter и BinaryReader");
            // Открыть средство двоичной записи в файл.
            var fileInfo = new FileInfo(@"Object\BinaryWriterReader.bin");
            using (FileStream fileStream = fileInfo.OpenWrite())
            using (var binaryWriter = new BinaryWriter(fileStream))
            {
                // Вывести на консоль тип BaseStream (FileStream в этом случае).
                Console.WriteLine("Базовый поток: {0}", binaryWriter.BaseStream);
                // Создать некоторые данные для сохранения в файле.
                double myDouble = 1234.67;
                int myInt = 34567;
                string myString = "А, В, C";
                binaryWriter.Write(myDouble);
                binaryWriter.Write(myInt);
                binaryWriter.Write(myString);
            }
            // Читать двоичные данные из потока.
            using (FileStream fileStream = fileInfo.OpenRead())
            using (var binaryReader = new BinaryReader(fileStream))
            {
                Console.WriteLine(binaryReader.ReadDouble());
                Console.WriteLine(binaryReader.ReadInt32());
                Console.WriteLine(binaryReader.ReadString());
            }
        }
    }
}
