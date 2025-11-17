namespace ClinicalDocument.Header.Custodian.RepresentedCustodianOrganization
{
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
}