using System.Xml.Serialization;

namespace ClinicalDocument.Common.Addr
{ 
    // Адрес
    public class Addr
    {
        [XmlAttribute("use")]
        public string Use { get; set; } // e.g. "H", "HP", "WP"

        [XmlElement("streetAddressLine")]
        public string StreetAddressLine { get; set; }

        [XmlElement("state")]
        public string State { get; set; }

        [XmlElement("city")]
        public string City { get; set; }

        [XmlElement("postalCode")]
        public string PostalCode { get; set; }

        [XmlElement("country")]
        public string Country { get; set; }
    }
}