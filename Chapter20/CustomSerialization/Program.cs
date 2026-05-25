using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Soap;

namespace CustomSerialization
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=> Настройка сериализации с использованием ISerializable");
            // Вспомните, что этот тип реализует интерфейс ISerializable.
            var stringData = new StringData();
            SoapFormatterSerialize(stringData, @"../../SerializedGraphObjects/StringData.soap");
            SoapFormatterDeserializeStringData(@"../../SerializedGraphObjects/StringData.soap");
            Console.ReadKey();

            var moreData = new MoreData();
            SoapFormatterSerialize(moreData, @"../../SerializedGraphObjects/MoreData.soap");
            SoapFormatterDeserializeMoreData(@"../../SerializedGraphObjects/MoreData.soap");
            Console.ReadKey();
        }

        static void SoapFormatterSerialize(object objGraph, string fileName)
        {
            var soapFormatter = new SoapFormatter();
            using (FileStream fileStream = File.Create(fileName))
                soapFormatter.Serialize(fileStream, objGraph);
            Console.WriteLine($"Сохранен граф объектов в файл {fileName} в формате SOAP.");
        }
        static void SoapFormatterDeserializeStringData(string fileName)
        {
            var soapFormatter = new SoapFormatter();
            StringData stringData = null;
            using (FileStream fileStream = File.OpenRead(fileName))
                stringData = (StringData)soapFormatter.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:\n{stringData}");
        }
        static void SoapFormatterDeserializeMoreData(string fileName)
        {
            SoapFormatter soapFormatter = new SoapFormatter();
            MoreData stringData;
            using (FileStream fileStream = File.OpenRead(fileName))
                stringData = (MoreData)soapFormatter.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:\n{stringData}");
        }
    }
}