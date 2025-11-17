namespace ClinicalDocument.Body.Entry.Observation
{
    public class Observation
    {
        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("value")]
        public ValueElement Value { get; set; }

        [XmlElement("effectiveTime")]
        public Timestamp EffectiveTime { get; set; }
    }
}