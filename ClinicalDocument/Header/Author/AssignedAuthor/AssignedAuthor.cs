namespace ClinicalDocument.Header.Author.AssignedAuthor
{
    public class AssignedAuthor
    {
        [XmlElement("id")]
        public List<Id> Id { get; set; } = new List<Id>();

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