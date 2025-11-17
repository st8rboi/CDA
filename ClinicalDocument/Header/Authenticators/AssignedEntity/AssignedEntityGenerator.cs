using Cda.Common;

namespace Cda.Header.Authenticators
{
    public class AssignedEntityGenerator
    {
        public AssignedEntity Create()
        {
            return new AssignedEntity
            {
                Ids = { new Id { Root = "1.2.643.100.3", Extension = "990011" } },
                AssignedPerson = new AssignedPerson
                {
                    Name = new PersonName
                    {
                        Family = "Сергеев",
                        Given = { "Сергей", "Сергеевич" }
                    }
                }
            };
        }
    }
}
