namespace ClinicalDocument.Body.Section
{
    public class Section
    {
        [XmlElement("templateId")]
        public Id TemplateId { get; set; }

        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("title")]
        public string Title { get; set; }

        [XmlElement("text")]
        public ClinicalDocumentSectionText Text { get; set; }

        [XmlElement("entry")]
        public List<EntryBase> Entries { get; set; } = new List<EntryBase>();
    }
}