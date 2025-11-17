using Cda.Common;

namespace Cda.Header.InformationRecipient
{
    public class ReceivedOrganizationGenerator
    {
        public ReceivedOrganization Create()
        {
            return new ReceivedOrganization
            {
                Id = new Id { Root = "1.2.643.100.3", Extension = "556677" },
                Name = "Поликлиника №3"
            };
        }
    }
}
