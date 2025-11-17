namespace ClinicalDocument.Body.Entry.Act
{
    public class Act
    {
        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("text")]
        public string Text { get; set; }
    }
}