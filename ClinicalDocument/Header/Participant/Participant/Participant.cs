namespace ClinicalDocument.Header.Participant.Participant
{
    // Participant (eg. страховой полис / направивший врач)
    public class Participant
    {
        [XmlElement("typeCode")]
        public string TypeCode { get; set; } // optional type

        [XmlElement("participantRole")]
        public ParticipantRole ParticipantRole { get; set; }
    }
}