using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace CdaR2.Telemed
{
    // -------------------------
    // Базовые типы
    // -------------------------
    public class Id
    {
        [XmlAttribute("root")]
        public string Root { get; set; }

        [XmlAttribute("extension")]
        public string Extension { get; set; }

        [XmlAttribute("assigningAuthorityName")]
        public string AssigningAuthorityName { get; set; }
    }

    public class Code
    {
        [XmlAttribute("code")]
        public string Code { get; set; }

        [XmlAttribute("codeSystem")]
        public string CodeSystem { get; set; }

        [XmlAttribute("codeSystemVersion")]
        public string CodeSystemVersion { get; set; }

        [XmlAttribute("codeSystemName")]
        public string CodeSystemName { get; set; }

        [XmlAttribute("displayName")]
        public string DisplayName { get; set; }
    }

    public class Timestamp
    {
        [XmlAttribute("value")]
        public string Value { get; set; }
    }

    public class ValueElement
    {
        [XmlAttribute("value")]
        public string Value { get; set; }
    }

    // Адрес
    public class Addr
    {
        [XmlAttribute("use")]
        public string Use { get; set; } // e.g. "H", "HP", "WP"

        [XmlElement("streetAddressLine")]
        public string StreetAddressLine { get; set; }

        [XmlElement("state")]
        public string State { get; set; }

        [XmlElement("city")]
        public string City { get; set; }

        [XmlElement("postalCode")]
        public string PostalCode { get; set; }

        [XmlElement("country")]
        public string Country { get; set; }
    }

    // Контакты
    public class Telecom
    {
        [XmlAttribute("use")]
        public string Use { get; set; } // e.g. "MC", "WP"

        [XmlAttribute("value")]
        public string Value { get; set; } // e.g. "tel:+7495..."
    }

    // Имя (person)
    public class PersonName
    {
        [XmlElement("family")]
        public string Family { get; set; }

        [XmlElement("given")]
        public List<string> Given { get; set; } = new List<string>();
    }

    // -------------------------
    // Клаccы для участников Header
    // -------------------------

    // Patient
    public class Patient
    {
        // R [1..1]
        [XmlElement("name")]
        public PersonName Name { get; set; }

        // R [1..1]
        [XmlElement("administrativeGenderCode")]
        public Code AdministrativeGenderCode { get; set; }

        // R [1..1]
        [XmlElement("birthTime")]
        public Timestamp BirthTime { get; set; }
    }

    public class PatientRole
    {
        // R [1..1] СНИЛС или id
        [XmlElement("id")]
        public List<Id> Ids { get; set; } = new List<Id>();

        // [0..1], [1..1] адрес регистрации / фактического
        [XmlElement("addr")]
        public List<Addr> Addrs { get; set; } = new List<Addr>();

        // [1..1] телефон(ы)
        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        // R [1..1]
        [XmlElement("patient")]
        public Patient Patient { get; set; }
    }

    // Author / AssignedAuthor
    public class AssignedPerson
    {
        [XmlElement("name")]
        public PersonName Name { get; set; }
    }

    public class RepresentedOrganization
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        [XmlElement("addr")]
        public Addr Addr { get; set; }
    }

    public class AssignedAuthor
    {
        [XmlElement("id")]
        public List<Id> Id { get; set; } = new List<Id>();

        [XmlElement("code")]
        public Code Code { get; set; } // должность

        [XmlElement("addr")]
        public Addr Addr { get; set; }

        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        [XmlElement("assignedPerson")]
        public AssignedPerson AssignedPerson { get; set; }

        [XmlElement("representedOrganization")]
        public RepresentedOrganization RepresentedOrganization { get; set; }
    }

    // Custodian
    public class RepresentedCustodianOrganization
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        // расширенные атрибуты tmk:ogrn / tmk:inn — сериализуются как элементы с пространством имен,
        // здесь для простоты используем простые строки; при необходимости можно добавить XmlNamespaceDeclarations.
        [XmlElement("tmk:ogrn", Namespace = "urn:tmk")]
        public string Ogrn { get; set; }

        [XmlElement("tmk:inn", Namespace = "urn:tmk")]
        public string Inn { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("telecom")]
        public Telecom Telecom { get; set; }

        [XmlElement("addr")]
        public Addr Addr { get; set; }
    }

    public class AssignedCustodian
    {
        [XmlElement("representedCustodianOrganization")]
        public RepresentedCustodianOrganization RepresentedCustodianOrganization { get; set; }
    }

    public class Custodian
    {
        [XmlElement("assignedCustodian")]
        public AssignedCustodian AssignedCustodian { get; set; }
    }

    // InformationRecipient
    public class ReceivedOrganization
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
    }

    public class IntendedRecipient
    {
        [XmlElement("receivedOrganization")]
        public ReceivedOrganization ReceivedOrganization { get; set; }
    }

    public class InformationRecipient
    {
        [XmlElement("intendedRecipient")]
        public IntendedRecipient IntendedRecipient { get; set; }
    }

    // AssignedEntity — для legalAuthenticator / authenticator
    public class AssignedEntity
    {
        [XmlElement("id")]
        public List<Id> Ids { get; set; } = new List<Id>();

        [XmlElement("code")]
        public Code Code { get; set; } // должность

        [XmlElement("addr")]
        public Addr Addr { get; set; }

        [XmlElement("telecom")]
        public List<Telecom> Telecoms { get; set; } = new List<Telecom>();

        [XmlElement("assignedPerson")]
        public AssignedPerson AssignedPerson { get; set; }

        [XmlElement("representedOrganization")]
        public RepresentedOrganization RepresentedOrganization { get; set; }
    }

    public class LegalAuthenticator
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("signatureCode")]
        public Code SignatureCode { get; set; } // code="S"

        [XmlElement("assignedEntity")]
        public AssignedEntity AssignedEntity { get; set; }
    }

    public class Authenticator
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("signatureCode")]
        public Code SignatureCode { get; set; }

        [XmlElement("assignedEntity")]
        public AssignedEntity AssignedEntity { get; set; }
    }

    // Participant (eg. страховой полис / направивший врач)
    public class Participant
    {
        [XmlElement("typeCode")]
        public string TypeCode { get; set; } // optional type

        [XmlElement("participantRole")]
        public ParticipantRole ParticipantRole { get; set; }
    }

    public class ParticipantRole
    {
        [XmlElement("id")]
        public Id Id { get; set; }

        [XmlElement("playingEntity")]
        public RepresentedOrganization PlayingEntity { get; set; }
    }

    // inFulfillmentOf — ссылка на направление
    public class InFulfillmentOf
    {
        [XmlElement("order")]
        public Order Order { get; set; }
    }

    public class Order
    {
        [XmlElement("id")]
        public Id Id { get; set; }
    }

    // documentationOf — кодирование события (дата, service)
    public class DocumentationOf
    {
        [XmlElement("serviceEvent")]
        public ServiceEvent ServiceEvent { get; set; }
    }

    public class ServiceEvent
    {
        [XmlElement("effectiveTime")]
        public Timestamp EffectiveTime { get; set; }

        [XmlElement("performer")]
        public Performer Performer { get; set; }
    }

    public class Performer
    {
        [XmlElement("assignedEntity")]
        public AssignedEntity AssignedEntity { get; set; }
    }

    // -------------------------
    // Тело документа (StructuredBody + Sections)
    // -------------------------
    public class ClinicalDocumentSectionText
    {
        // free-form text, может содержать XHTML; здесь как простая строка
        [XmlText]
        public string Text { get; set; }
    }

    public class EntryBase
    {
        // универсальный контейнер для entry / observation / act
        [XmlAttribute("typeCode")]
        public string TypeCode { get; set; }

        [XmlElement("observation")]
        public Observation Observation { get; set; }

        [XmlElement("act")]
        public Act Act { get; set; }
    }

    public class Observation
    {
        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("value")]
        public ValueElement Value { get; set; }

        [XmlElement("effectiveTime")]
        public Timestamp EffectiveTime { get; set; }
    }

    public class Act
    {
        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("text")]
        public string Text { get; set; }
    }

    public class Section
    {
        [XmlElement("templateId")]
        public Id TemplateId { get; set; }

        [XmlElement("code")]
        public Code Code { get; set; }

        [XmlElement("title")]
        public string Title { get; set; }

        [XmlElement("text")]
        public ClinicalDocumentSectionText Text { get; set; }

        [XmlElement("entry")]
        public List<EntryBase> Entries { get; set; } = new List<EntryBase>();
    }

    public class ComponentSection
    {
        [XmlElement("section")]
        public Section Section { get; set; }
    }

    public class StructuredBody
    {
        [XmlElement("component")]
        public List<ComponentSection> Components { get; set; } = new List<ComponentSection>();
    }

    public class Component
    {
        [XmlElement("structuredBody")]
        public StructuredBody StructuredBody { get; set; }
    }

    // -------------------------
    // Root ClinicalDocument (расширенный)
    // -------------------------
    [XmlRoot("ClinicalDocument", Namespace = "urn:hl7-org:v3")]
    public class ClinicalDocument
    {
        // R [1..1] Область применения документа (Страна: RU)
        [XmlElement("realmCode")]
        public Code RealmCode { get; set; } = new Code { CodeX = "RU" };

        // R [1..1] Указатель на использование CDA R2 (POCD_HD000040)
        [XmlElement("typeId")]
        public Id TypeId { get; set; } = new Id
        {
            Root = "2.16.840.1.113883.1.3",
            Extension = "POCD_HD000040"
        };

        // R [1..1] templateId
        [XmlElement("templateId")]
        public Id TemplateId { get; set; } = new Id
        {
            Root = "1.2.643.5.1.13.2.7.5.1.36.3"
        };

        // R [1..1] id
        [XmlElement("id")]
        public Id Id { get; set; }

        // R [1..1] code
        [XmlElement("code")]
        public Code Code { get; set; }

        // R [1..1] title
        [XmlElement("title")]
        public string Title { get; set; }

        // R [1..1] effectiveTime
        [XmlElement("effectiveTime")]
        public Timestamp EffectiveTime { get; set; }

        // R [1..1] confidentialityCode
        [XmlElement("confidentialityCode")]
        public Code ConfidentialityCode { get; set; }

        // R [1..1] languageCode
        [XmlElement("languageCode")]
        public Code LanguageCode { get; set; } = new Code { CodeX = "ru-RU" };

        // R [1..1] setId
        [XmlElement("setId")]
        public Id SetId { get; set; }

        // R [1..1] versionNumber
        [XmlElement("versionNumber")]
        public ValueElement VersionNumber { get; set; }

        // R [1..1] recordTarget
        [XmlElement("recordTarget")]
        public RecordTarget RecordTarget { get; set; }

        // R [1..1] author
        [XmlElement("author")]
        public Author Author { get; set; }

        // R [1..1] custodian
        [XmlElement("custodian")]
        public Custodian Custodian { get; set; }

        // R [1..1] informationRecipient
        [XmlElement("informationRecipient")]
        public InformationRecipient InformationRecipient { get; set; }

        // R [1..1] legalAuthenticator
        [XmlElement("legalAuthenticator")]
        public LegalAuthenticator LegalAuthenticator { get; set; }

        // R [1..1] authenticator
        [XmlElement("authenticator")]
        public Authenticator Authenticator { get; set; }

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
        public Component Component { get; set; }
    }

    // wrapper classes for recordTarget and author to match XML structure
    public class RecordTarget
    {
        [XmlElement("patientRole")]
        public PatientRole PatientRole { get; set; }
    }

    public class Author
    {
        [XmlElement("time")]
        public Timestamp Time { get; set; }

        [XmlElement("assignedAuthor")]
        public AssignedAuthor AssignedAuthor { get; set; }
    }

    // -------------------------
    // Примеры заполнения шаблонов секций (можно расширить по требованиям уровня 3)
    // -------------------------

    // Factory helper: метод для быстрого создания секции
    public static class SectionFactory
    {
        public static ComponentSection CreateSimpleSection(string templateRoot, string code, string codeSystem, string title, string text)
        {
            return new ComponentSection
            {
                Section = new Section
                {
                    TemplateId = new Id { Root = templateRoot },
                    Code = new Code { CodeX = code, CodeSystem = codeSystem },
                    Title = title,
                    Text = new ClinicalDocumentSectionText { Text = text },
                    Entries = new List<EntryBase>()
                }
            };
        }
    }
}
