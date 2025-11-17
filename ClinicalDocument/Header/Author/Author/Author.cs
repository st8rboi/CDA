namespace ClinicalDocument.Header.Author.Author
{
    public class Author
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("assignedAuthor")]
        public AssignedAuthor AssignedAuthor { get; set; }
    }
}
