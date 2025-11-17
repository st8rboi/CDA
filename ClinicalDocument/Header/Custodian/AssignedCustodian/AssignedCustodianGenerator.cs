namespace Cda.Header.Custodian
{
    public class AssignedCustodianGenerator
    {
        private readonly RepresentedCustodianOrganizationGenerator _orgGen;

        public AssignedCustodianGenerator(RepresentedCustodianOrganizationGenerator gen)
        {
            _orgGen = gen;
        }

        public AssignedCustodian Create()
        {
            return new AssignedCustodian
            {
                RepresentedCustodianOrganization = _orgGen.Create()
            };
        }
    }
}
