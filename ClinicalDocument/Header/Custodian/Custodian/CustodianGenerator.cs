namespace Cda.Header.Custodian
{
    public class CustodianGenerator
    {
        private readonly AssignedCustodianGenerator _assignedGen;

        public CustodianGenerator(AssignedCustodianGenerator gen)
        {
            _assignedGen = gen;
        }

        public Custodian Create()
        {
            return new Custodian
            {
                AssignedCustodian = _assignedGen.Create()
            };
        }
    }
}
