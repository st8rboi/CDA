using Cda.Common;

namespace Cda.Header.Author
{
    public class RepresentedOrganizationGenerator
    {
        public RepresentedOrganization Create()
        {
            return new RepresentedOrganization
            {
                Id = new Id { Root = "1.2.643.5.1.13.13.12.2.77" },
                Name = "ГКБ №1",
                Addr = new Addr { City = "Москва" },
                Telecoms = { new Telecom { Value = "tel:+74950000000" } }
            };
        }
    }
}
