namespace ClinicalDocument.Header.Author.AssignedPerson
{
    // Author / AssignedAuthor
    public class AssignedPerson
    {
        [XmlElement("name")]
        public PersonName Name { get; set; }
    }
}