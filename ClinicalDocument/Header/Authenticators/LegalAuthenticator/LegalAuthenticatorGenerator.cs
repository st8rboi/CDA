using System;

namespace Cda.Header.Authenticators
{
    public class LegalAuthenticatorGenerator
    {
        private readonly AssignedEntityGenerator _entityGen;

        public LegalAuthenticatorGenerator(AssignedEntityGenerator gen)
        {
            _entityGen = gen;
        }

        public LegalAuthenticator Create()
        {
            return new LegalAuthenticator
            {
                Time = new Timestamp { Value = DateTime.Now.ToString("yyyyMMddHHmm") },
                SignatureCode = new Code { CodeX = "S" },
                AssignedEntity = _entityGen.Create()
            };
        }
    }
}
