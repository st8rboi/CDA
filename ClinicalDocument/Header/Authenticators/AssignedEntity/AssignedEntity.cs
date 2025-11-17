namespace ClinicalDocument.Header.Authenticators.AssignedEntity
{
    // AssignedEntity — для legalAuthenticator / authenticator
    public class AssignedEntity
    {
        [XmlElement("id")]
        public List<Id> Ids { get; set; } = new List<Id>();

        [XmlElement("code")]
        public Code Code { get; set; } // должность

        [XmlElement("addr")]
        public Addr Addr { get; set; }

        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        [XmlElement("assignedPerson")]
        public AssignedPerson AssignedPerson { get; set; }

        [XmlElement("representedOrganization")]
        public RepresentedOrganization RepresentedOrganization { get; set; }
    }
}