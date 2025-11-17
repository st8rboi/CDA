namespace ClinicalDocument.Body.StructuredBody
{
    public class StructuredBody
    {
        [XmlElement("component")]
        public List<ComponentSection> Components { get; set; } = new List<ComponentSection>();
    }
}