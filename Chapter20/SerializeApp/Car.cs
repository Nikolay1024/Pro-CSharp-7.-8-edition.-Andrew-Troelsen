using System;
using System.Linq;
using System.Xml.Serialization;

namespace CarLibrary
{
    [Serializable]
    public class Radio
    {
        public bool HasTweeters;        // Динамик
        public bool HasSubWoofers;      // Сабвуфер
        public double[] StationPresets; // Предустановки станций
        [NonSerialized]
        public string RadioID = "XF-552RR6";
        public override string ToString()
        {
            string stationPresetsString = StationPresets?.Aggregate("", (accumulate, elem) => accumulate + "-" + elem.ToString());
            return $"HasTweeters : {HasTweeters}\n" +
                   $"HasSubWoofers : {HasSubWoofers}\n" +
                   $"StationPresets : {stationPresetsString}\n" +
                   $"RadioID : {RadioID}\n";
        }
    }

    [Serializable]
    public class Car
    {
        [XmlElement("TheBestRadio")]
        public Radio TheRadio = new Radio();
        public bool IsHatchBack;
        public override string ToString()
        {
            return $"{TheRadio}" +
                   $"IsHatchBack : {IsHatchBack}\n";
        }
    }

    [Serializable]
    [XmlRoot(Namespace = "http://www.MyCompany.com")]
    public class JamesBondCar : Car
    {
        [XmlAttribute]
        public bool CanFly;
        [XmlAttribute]
        public bool CanSubmerge;

        // XmlSerializer требует стандартного конструктора!
        public JamesBondCar() { }
        public JamesBondCar(bool canFly, bool canSubmerge)
        {
            CanFly = canFly;
            CanSubmerge = canSubmerge;
        }
        public override string ToString()
        {
            return $"{base.ToString()}" +
                   $"CanFly : {CanFly}\n" +
                   $"CanSubmerge : {CanSubmerge}\n";
        }
    }
}
