using System.Xml.Serialization;

namespace ClinicalDocument.Common.Id
{
    public class Id
    {
        [XmlAttribute("root")]
        public string Root { get; set; }

        [XmlAttribute("extension")]
        public string Extension { get; set; }

        [XmlAttribute("assigningAuthorityName")]
        public string AssigningAuthorityName { get; set; }
    }
}