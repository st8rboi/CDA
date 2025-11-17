namespace Cda.Header.Documentation
{
    public class PerformerGenerator
    {
        public Performer Create()
        {
            return new Performer
            {
                AssignedEntity = new AssignedEntity
                {
                    AssignedPerson = new AssignedPerson
                    {
                        Name = new PersonName
                        {
                            Family = "Ильин",
                            Given = { "Илья", "Игоревич" }
                        }
                    }
                }
            };
        }
    }
}

