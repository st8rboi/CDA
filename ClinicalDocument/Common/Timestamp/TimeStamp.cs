using System.Xml.Serialization;
namespace ClinicalDocument.Common.Timestamp
{
public class Timestamp
    {
        [XmlAttribute("value")]
        public string Value { get; set; } = string.Empty;
    }
}