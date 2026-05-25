using System;
using System.Runtime.Serialization;

namespace CustomSerialization
{
    [Serializable]
    class StringData : ISerializable
    {
        string DataItemOne = "First data block";
        string DataItemTwo = "More data";

        public StringData() { }
        // Конструктор неявно вызывается после десериализации данных потока в граф объектов.
        protected StringData(SerializationInfo si, StreamingContext ctx)
        {
            DataItemOne = si.GetString("Item1").ToLower();
            DataItemTwo = si.GetString("Item2").ToLower();
        }

        // Метод неявно вызывается при сериализации графа объектов в поток данных.
        void ISerializable.GetObjectData(SerializationInfo si, StreamingContext ctx)
        {
            si.AddValue("Item1", DataItemOne.ToUpper());
            si.AddValue("Item2", DataItemTwo.ToUpper());
        }
        public override string ToString()
        {
            return $"{DataItemOne}\n{DataItemTwo}\n";
        }
    }
}