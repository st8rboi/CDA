namespace Cda.Header.InformationRecipient
{
    public class InformationRecipientGenerator
    {
        private readonly IntendedRecipientGenerator _intendedGenerator;

        public InformationRecipientGenerator(IntendedRecipientGenerator gen)
        {
            _intendedGenerator = gen;
        }

        public InformationRecipient Create()
        {
            return new InformationRecipient
            {
                IntendedRecipient = _intendedGenerator.Create()
            };
        }
    }
}
