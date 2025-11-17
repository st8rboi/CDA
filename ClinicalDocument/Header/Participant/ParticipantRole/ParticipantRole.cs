namespace ClinicalDocument.Header.Participant.ParticipantRole
{
    public class ParticipantRole
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("playingEntity")]
        public RepresentedOrganization PlayingEntity { get; set; }
    }
}