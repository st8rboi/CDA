namespace ClinicalDocument.Header.Author.RepresentedOrganization
{
    public class RepresentedOrganization
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        [XmlElement("addr")]
        public Addr Addr { get; set; }
    }
}