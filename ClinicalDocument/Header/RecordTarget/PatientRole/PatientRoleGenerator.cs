using Cda.Common;

namespace Cda.Header.RecordTarget
{
    public class PatientRoleGenerator
    {
        private readonly PatientGenerator _patientGen;

        public PatientRoleGenerator(PatientGenerator patient)
        {
            _patientGen = patient;
        }

        public PatientRole Create()
        {
            return new PatientRole
            {
                Ids = { new Id { Root = "1.2.643.100.3", Extension = "12345678901" } },
                Addrs = { new Addr { City = "Москва" } },
                Telecoms = { new Telecom { Value = "tel:+70000000000" } },
                Patient = _patientGen.Create()
            };
        }
    }
}
