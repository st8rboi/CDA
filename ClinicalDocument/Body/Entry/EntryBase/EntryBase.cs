namespace ClinicalDocument.Body.Entry.EntryBase
{
    public class EntryBase
    {
        // универсальный контейнер для entry / observation / act
        [XmlAttribute("typeCode")]
        public string TypeCode { get; set; }

        [XmlElement("observation")]
        public Observation Observation { get; set; }

        [XmlElement("act")]
        public Act Act { get; set; }
    }
}