using System.Xml.Serialization;

namespace ClinicalDocument.Common.Telecom
{
    // Контакты
    public class Telecom
    {
        [XmlAttribute("use")]
        public required string Use { get; set; } // e.g. "MC", "WP"

        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty; // e.g. "tel:+7495..."
    }
}