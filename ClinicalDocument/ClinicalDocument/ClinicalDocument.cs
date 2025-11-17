namespace ClinicalDocument.ClinicalDocument
{
    [XmlRoot("ClinicalDocument", Namespace = "urn:hl7-org:v3")]
    public class ClinicalDocument
    {
        // R [1..1] Область применения документа (Страна: RU)
        [XmlElement("realmCode")]
        public required Code RealmCode { get; set; } = new Code { Code = "RU" };

        // R [1..1] Указатель на использование CDA R2 (POCD_HD000040)
        [XmlElement("typeId")]
        public required Id TypeId { get; set; } = new Id
        {
            Root = "2.16.840.1.113883.1.3",
            Extension = "POCD_HD000040"
        };

        // R [1..1] templateId
        [XmlElement("templateId")]
        public required Id TemplateId { get; set; } = new Id
        {
            Root = "1.2.643.5.1.13.2.7.5.1.36.3"
        };

        // R [1..1] id
        [XmlElement("id")]
        public required Id Id { get; set; }

        // R [1..1] code
        [XmlElement("code")]
        public required DocumentCode Code { get; set; }

        // R [1..1] title
        [XmlElement("title")]
        public required string Title { get; set; }

        // R [1..1] effectiveTime
        [XmlElement("effectiveTime")]
        public required Timestamp EffectiveTime { get; set; }

        // R [1..1] confidentialityCode
        [XmlElement("confidentialityCode")]
        public required DocumentCode ConfidentialityCode { get; set; }

        // R [1..1] languageCode
        [XmlElement("languageCode")]
        public required DocumentCode LanguageCode { get; set; } = new DocumentCode { Code = "ru-RU" };

        // R [1..1] setId
        [XmlElement("setId")]
        public required Id SetId { get; set; }

        // R [1..1] versionNumber
        [XmlElement("versionNumber")]
        public required ValueElement VersionNumber { get; set; }

        // R [1..1] recordTarget
        [XmlElement("recordTarget")]
        public required RecordTarget RecordTarget { get; set; }

        // R [1..1] author
        [XmlElement("author")]
        public required Author Author { get; set; }

        // R [1..1] custodian
        [XmlElement("custodian")]
        public required Custodian Custodian { get; set; }

        // R [1..1] informationRecipient
        [XmlElement("informationRecipient")]
        public required InformationRecipient InformationRecipient { get; set; }

        // R [1..1] legalAuthenticator
        [XmlElement("legalAuthenticator")]
        public required LegalAuthenticator LegalAuthenticator { get; set; }

        // R [1..1] authenticator
        [XmlElement("authenticator")]
        public required Authenticator Authenticator { get; set; }

        // [0..*] participant
        [XmlElement("participant")]
        public List<Participant> Participants { get; set; } = new List<Participant>();

        // [0..1] inFulfillmentOf
        [XmlElement("inFulfillmentOf")]
        public InFulfillmentOf InFulfillmentOf { get; set; }

        // [0..1] documentationOf
        [XmlElement("documentationOf")]
        public DocumentationOf DocumentationOf { get; set; }

        // R [1..1] structured body (component -> structuredBody -> sections)
        [XmlElement("component")]
        public required Component Component { get; set; }
    }
}