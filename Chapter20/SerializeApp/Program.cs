using CarLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization.Formatters.Soap;
using System.Xml.Serialization;

namespace SerializeApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=> Сериализация объектов с использованием BinaryFormatter, SoapFormatter, XmlSerializer");
            // Создать объект JamesBondCar и установить состояние.
            var radio = new Radio()
            {
                HasTweeters = true,
                StationPresets = new double[] { 89.3, 105.1, 97.1 }
            };
            var jamesBondCar = new JamesBondCar()
            {
                CanFly = true,
                CanSubmerge = false,
                TheRadio = radio
            };

            BinaryFormatterSerialize(jamesBondCar, @"../../SerializedGraphObjects/BinaryCar.bin");
            Console.ReadKey();
            BinaryFormatterDeserialize(@"../../SerializedGraphObjects/BinaryCar.bin");
            Console.ReadKey();

            SoapFormatterSerialize(jamesBondCar, @"../../SerializedGraphObjects/SoapCar.soap");
            Console.ReadKey();
            SoapFormatterDeserialize(@"../../SerializedGraphObjects/SoapCar.soap");
            Console.ReadKey();

            XmlSerialize(jamesBondCar, @"../../SerializedGraphObjects/XmlCar.xml");
            Console.ReadKey();
            XmlDeserialize(@"../../SerializedGraphObjects/XmlCar.xml");
            Console.ReadKey();

            var carsList = new List<JamesBondCar>()
            {
                new JamesBondCar(true, true),
                new JamesBondCar(true, false),
                new JamesBondCar(false, true),
                new JamesBondCar(false, false)
            };
            XmlSerializeList(carsList, @"../../SerializedGraphObjects/XmlCarsList.xml");
            Console.ReadKey();
            XmlDeserializeList(@"../../SerializedGraphObjects/XmlCarsList.xml");
            Console.ReadKey();
        }

        static void BinaryFormatterSerialize(object objGraph, string fileName)
        {
            var binaryFormatter = new BinaryFormatter();
            using (FileStream fileStream = File.Create(fileName))
                binaryFormatter.Serialize(fileStream, objGraph);
            Console.WriteLine($"Сохранен граф объектов в файл {fileName} в двоичном формате.");
        }
        static void BinaryFormatterDeserialize(string fileName)
        {
            // Прочитать объект JamesBondCar из файла в двоичном формате.
            var binaryFormatter = new BinaryFormatter();
            JamesBondCar jamesBondCar = null;
            using (FileStream fileStream = File.OpenRead(fileName))
                jamesBondCar = (JamesBondCar)binaryFormatter.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:\n{jamesBondCar}");
        }

        static void SoapFormatterSerialize(object objGraph, string fileName)
        {
            var soapFormatter = new SoapFormatter();
            using (FileStream fileStream = File.Create(fileName))
                soapFormatter.Serialize(fileStream, objGraph);
            Console.WriteLine($"Сохранен граф объектов в файл {fileName} в формате SOAP.");
        }
        static void SoapFormatterDeserialize(string fileName)
        {
            // Прочитать граф объектов JamesBondCar из файла в формате SOAP.
            var soapFormatter = new SoapFormatter();
            JamesBondCar jamesBondCar = null;
            using (FileStream fileStream = File.OpenRead(fileName))
                jamesBondCar = (JamesBondCar)soapFormatter.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:\n{jamesBondCar}");
        }

        static void XmlSerialize(object objGraph, string fileName)
        {
            var xmlSerializer = new XmlSerializer(typeof(JamesBondCar));
            using (FileStream fileStream = File.Create(fileName))
                xmlSerializer.Serialize(fileStream, objGraph);
            Console.WriteLine($"Сохранен граф объектов в файл {fileName} в формате XML.");
        }
        static void XmlDeserialize(string fileName)
        {
            // Прочитать граф объектов JamesBondCar из файла в формате XML.
            var xmlSerializer = new XmlSerializer(typeof(JamesBondCar));
            JamesBondCar jamesBondCar = null;
            using (FileStream fileStream = File.OpenRead(fileName))
                jamesBondCar = (JamesBondCar)xmlSerializer.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:\n{jamesBondCar}");
        }

        static void XmlSerializeList(object objGraph, string fileName)
        {
            var xmlSerializer = new XmlSerializer(typeof(List<JamesBondCar>));
            using (FileStream fileStream = File.Create(fileName))
                xmlSerializer.Serialize(fileStream, objGraph);
            Console.WriteLine($"Сохранен граф объектов в файл {fileName} в формате XML.");
        }
        static void XmlDeserializeList(string fileName)
        {
            // Прочитать граф объектов List<JamesBondCar> из файла в формате XML.
            var xmlSerializer = new XmlSerializer(typeof(List<JamesBondCar>));
            List<JamesBondCar> carsList = null;
            using (FileStream fileStream = File.OpenRead(fileName))
                carsList = (List<JamesBondCar>)xmlSerializer.Deserialize(fileStream);
            Console.WriteLine($"{fileName}:");
            for (int i = 0; i < carsList.Count; i++)
                Console.WriteLine($"{i + 1})\n{carsList[i]}");
        }
    }
}