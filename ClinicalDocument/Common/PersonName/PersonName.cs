using System.Xml.Serialization;
namespace ClinicalDocument.Common.PersonName
{

// Имя (person)
public class PersonName
    {
        [XmlElement("family")]
        public string Family { get; set; } = string.Empty;

        [XmlElement("given")]
        public List<string> Given { get; set; } = [];
    }
}