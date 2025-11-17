namespace Cda.Header.InformationRecipient
{
    public class IntendedRecipientGenerator
    {
        private readonly ReceivedOrganizationGenerator _orgGen;

        public IntendedRecipientGenerator(ReceivedOrganizationGenerator org)
        {
            _orgGen = org;
        }

        public IntendedRecipient Create()
        {
            return new IntendedRecipient
            {
                ReceivedOrganization = _orgGen.Create()
            };
        }
    }
}
