using System;
using System.Runtime.Serialization;

namespace CustomSerialization
{
    [Serializable]
    class MoreData
    {
        string DataItemOne = "First data block";
        string DataItemTwo = "More data";

        [OnSerializing]
        // Метод неявно вызывается при сериализации графа объектов в поток данных.
        void OnSerializing(StreamingContext context)
        {
            DataItemOne = DataItemOne.ToUpper();
            DataItemTwo = DataItemTwo.ToUpper();
        }
        [OnDeserialized]
        // Метод неявно вызывается после десериализации данных потока в граф объектов.
        void OnDeserialized(StreamingContext context)
        {
            DataItemOne = DataItemOne.ToLower();
            DataItemTwo = DataItemTwo.ToLower();
        }
        public override string ToString()
        {
            return $"{DataItemOne}\n{DataItemTwo}\n";
        }
    }
}