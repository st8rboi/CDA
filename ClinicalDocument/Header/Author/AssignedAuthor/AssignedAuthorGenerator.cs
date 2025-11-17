using Cda.Common;

namespace Cda.Header.Author
{
    public class AssignedAuthorGenerator
    {
        private readonly AssignedPersonGenerator _personGen;
        private readonly RepresentedOrganizationGenerator _orgGen;

        public AssignedAuthorGenerator(
            AssignedPersonGenerator person,
            RepresentedOrganizationGenerator org)
        {
            _personGen = person;
            _orgGen = org;
        }

        public AssignedAuthor Create()
        {
            return new AssignedAuthor
            {
                Id = { new Id { Root = "1.2.643.100.3", Extension = "9001002000" } },
                AssignedPerson = _personGen.Create(),
                RepresentedOrganization = _orgGen.Create()
            };
        }
    }
}
