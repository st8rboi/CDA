using Cda.Common;

namespace Cda.Header.Participant
{
    public class ParticipantGenerator
    {
        public Participant Create()
        {
            return new Participant
            {
                TypeCode = "REF",
                ParticipantRole = new ParticipantRole
                {
                    Id = new Id { Root = "1.2.643.100.3", Extension = "555111" }
                }
            };
        }
    }
}
