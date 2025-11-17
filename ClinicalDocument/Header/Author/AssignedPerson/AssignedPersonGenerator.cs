using Cda.Common;

namespace Cda.Header.Author
{
    public class AssignedPersonGenerator
    {
        public AssignedPerson Create()
        {
            return new AssignedPerson
            {
                Name = new PersonName
                {
                    Family = "Петров",
                    Given = { "Петр", "Петрович" }
                }
            };
        }
    }
}
