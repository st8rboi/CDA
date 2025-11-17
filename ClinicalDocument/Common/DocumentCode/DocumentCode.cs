using System.Xml.Serialization;

namespace ClinicalDocument.Common.Code
{
public class DocumentCode
    {
        [XmlAttribute("code")]
        public string Code { get; set; } = string.Empty;

        [XmlAttribute("codeSystem")]
        public string CodeSystem { get; set; } = string.Empty;

        [XmlAttribute("codeSystemVersion")]
        public string CodeSystemVersion { get; set; } = string.Empty;

        [XmlAttribute("codeSystemName")]
        public string CodeSystemName { get; set; } = string.Empty;

        [XmlAttribute("displayName")]
        public string DisplayName { get; set; } = string.Empty;
    }
}