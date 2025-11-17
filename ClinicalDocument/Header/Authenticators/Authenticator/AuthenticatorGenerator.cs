using System;

namespace Cda.Header.Authenticators
{
    public class AuthenticatorGenerator
    {
        private readonly AssignedEntityGenerator _entityGen;

        public AuthenticatorGenerator(AssignedEntityGenerator gen)
        {
            _entityGen = gen;
        }

        public Authenticator Create()
        {
            return new Authenticator
            {
                Time = new Timestamp { Value = DateTime.Now.ToString("yyyyMMddHHmm") },
                SignatureCode = new Code { CodeX = "S" },
                AssignedEntity = _entityGen.Create()
            };
        }
    }
}
