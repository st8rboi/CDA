using System.Xml.Serialization;
using ClinicalDocument.Common.Id;
using ClinicalDocument.Common.Addr;
using ClinicalDocument.Common.Telecom;

namespace ClinicalDocument.Header.RecordTarget.PatientRole
{
    public class PatientRole
    {
        // R [1..1] СНИЛС или id
        [XmlElement("id")]
        public List<Id> Ids { get; set; } = [];

        // [0..1], [1..1] адрес регистрации / фактического
        [XmlElement("addr")]
        public List<Addr> Addrs { get; set; } = [];

        // [1..1] телефон(ы)
        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = [];

        // R [1..1]
        [XmlElement("patient")]
        public required PatientRole Patient { get; set; }
    }
}