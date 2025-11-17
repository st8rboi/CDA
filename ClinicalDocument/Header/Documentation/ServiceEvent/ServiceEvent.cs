namespace ClinicalDocument.Header.Documentation.DocumentationOf
{
    public class ServiceEvent
    {
        [XmlElement("effectiveTime")]
        public Timestamp EffectiveTime { get; set; }

        [XmlElement("performer")]
        public Performer Performer { get; set; }
    }
}