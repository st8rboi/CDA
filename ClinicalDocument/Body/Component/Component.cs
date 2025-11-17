namespace ClinicalDocument.Body
{
    public class Component
    {
        [XmlElement("structuredBody")]
        public StructuredBody StructuredBody { get; set; }
    }
}