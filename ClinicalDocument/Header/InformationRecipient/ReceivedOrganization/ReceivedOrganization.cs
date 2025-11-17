namespace ClinicalDocument.Header.InformationRecipient.ReceivedOrganization
{
    // InformationRecipient
    public class ReceivedOrganization
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
    }
}