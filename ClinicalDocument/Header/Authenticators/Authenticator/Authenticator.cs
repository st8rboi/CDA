namespace ClinicalDocument.Header.Authenticators
{
    public class Authenticator
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("signatureCode")]
        public Code SignatureCode { get; set; }

        [XmlElement("assignedEntity")]
        public AssignedEntity AssignedEntity { get; set; }
    }
}