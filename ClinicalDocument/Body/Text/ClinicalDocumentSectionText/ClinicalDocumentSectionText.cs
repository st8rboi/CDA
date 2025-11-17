namespace ClinicalDocument.Body.Text.ClinicalDocumentSectionText
{
    public class ClinicalDocumentSectionText
    {
        // free-form text, может содержать XHTML; здесь как простая строка
        [XmlText]
        public string Text { get; set; }
    }
}