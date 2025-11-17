namespace ClinicalDocument.Header.RecordTarget.RecordTarget
{
    // Классы-обёртки для recordTarget и author, чтобы соответствовать структуре XML
    public class RecordTarget
    {
        [XmlElement("patientRole")]
        public PatientRole PatientRole { get; set; }
    }
}