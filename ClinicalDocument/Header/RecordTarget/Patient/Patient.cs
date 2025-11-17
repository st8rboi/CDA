using System.Xml.Serialization;
using ClinicalDocument.Common.DocumentCode;
using ClinicalDocument.Common.PersonName;
using ClinicalDocument.Common.Timestamp;

namespace ClinicalDocument.Header.RecordTarget.Patient
{
    public class Patient
    {
        // R [1..1]
        [XmlElement("name")]
        public required PersonName Name { get; set; }

        // R [1..1]
        [XmlElement("administrativeGenderCode")]
        public required DocumentCode AdministrativeGenderCode { get; set; }

        // R [1..1]
        [XmlElement("birthTime")]
        public required Timestamp BirthTime { get; set; }
    }
}
