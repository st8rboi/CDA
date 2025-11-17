namespace ClinicalDocument.Header.Authenticators.LegalAuthenticator
{
    public class LegalAuthenticator
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("signatureCode")]
        public Code SignatureCode { get; set; } // code="S"

        [XmlElement("assignedEntity")]
        public AssignedEntity AssignedEntity { get; set; }
    }
}