namespace ClinicalDocument.Header.Documentation.DocumentationOf
{
    // documentationOf — кодирование события (дата, service)
    public class DocumentationOf
    {
        [XmlElement("serviceEvent")]
        public ServiceEvent ServiceEvent { get; set; }
    }
}