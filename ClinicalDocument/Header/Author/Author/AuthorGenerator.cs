using System;

namespace Cda.Header.Author
{
    public class AuthorGenerator
    {
        private readonly AssignedAuthorGenerator _assignedAuthorGenerator;

        public AuthorGenerator(AssignedAuthorGenerator gen)
        {
            _assignedAuthorGenerator = gen;
        }

        public Author Create()
        {
            return new Author
            {
                Time = new Timestamp { Value = DateTime.Now.ToString("yyyyMMddHHmm") },
                AssignedAuthor = _assignedAuthorGenerator.Create()
            };
        }
    }
}
