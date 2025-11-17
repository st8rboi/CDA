using Cda.Common;

namespace Cda.Header.Custodian
{
    public class RepresentedCustodianOrganizationGenerator
    {
        public RepresentedCustodianOrganization Create()
        {
            return new RepresentedCustodianOrganization
            {
                Id = new Id { Root = "1.2.643.100.1", Extension = "1234567890" },
                Name = "Министерство здравоохранения РФ",
                Ogrn = "1027700000000",
                Inn = "7700000000",
                Addr = new Addr { City = "Москва" }
            };
        }
    }
}
