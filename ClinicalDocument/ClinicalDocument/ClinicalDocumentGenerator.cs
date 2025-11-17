using System;
using Cda.Common;
using Cda.Header;

namespace Cda
{
    public class ClinicalDocumentGenerator(
        RecordTargetGenerator rt,
        AuthorGenerator author,
        CustodianGenerator custodian,
        InformationRecipientGenerator info,
        LegalAuthenticatorGenerator legalAuth,
        AuthenticatorGenerator auth,
        InFulfillmentOfGenerator fulfill,
        DocumentationOfGenerator doc)
    {
        private readonly RecordTargetGenerator _recordTargetGenerator = rt;
        private readonly AuthorGenerator _authorGenerator = author;
        private readonly CustodianGenerator _custodianGenerator = custodian;
        private readonly InformationRecipientGenerator _infoRecipientGenerator = info;
        private readonly LegalAuthenticatorGenerator _legalAuthGenerator = legalAuth;
        private readonly AuthenticatorGenerator _authenticatorGenerator = auth;
        private readonly InFulfillmentOfGenerator _inFulfillmentOfGenerator = fulfill;
        private readonly DocumentationOfGenerator _documentationGenerator = doc;

        public ClinicalDocument Create()
        {
            return new ClinicalDocument
            {
                Id = new Id { Root = Guid.NewGuid().ToString() },
                Code = new Code
                {
                    Code = "36",
                    CodeSystem = "1.2.643.5.1.13.13.99.2.195",
                    DisplayName = "Протокол телемедицинской консультации"
                },
                Title = "Протокол консультации",
                EffectiveTime = new Timestamp { Value = DateTime.Now.ToString("yyyyMMddHHmm") },
                ConfidentialityCode = new Code
                {
                    CodeX = "N",
                    CodeSystem = "1.2.643.5.1.13.13.99.2.285",
                },
                SetId = new Id { Root = Guid.NewGuid().ToString() },
                VersionNumber = new ValueElement { Value = "1" },

                RecordTarget = _recordTargetGenerator.Create(),
                Author = _authorGenerator.Create(),
                Custodian = _custodianGenerator.Create(),
                InformationRecipient = _infoRecipientGenerator.Create(),
                LegalAuthenticator = _legalAuthGenerator.Create(),
                Authenticator = _authenticatorGenerator.Create(),
                InFulfillmentOf = _inFulfillmentOfGenerator.Create(),
                DocumentationOf = _documentationGenerator.Create()
            };
        }
    }
}
