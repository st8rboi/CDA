namespace ClinicalDocument.Header.InFulfillmentOf.InFulfillmentOf
{
    // inFulfillmentOf — ссылка на направление
    public class InFulfillmentOf
    {
        [XmlElement("order")]
        public Order Order { get; set; }
    }
}