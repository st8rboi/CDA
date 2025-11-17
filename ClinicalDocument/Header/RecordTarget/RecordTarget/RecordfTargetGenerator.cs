using Cda.Common;

namespace Cda.Header.RecordTarget
{
    public class RecordTargetGenerator
    {
        private readonly PatientRoleGenerator _patientRoleGen;

        public RecordTargetGenerator(PatientRoleGenerator gen)
        {
            _patientRoleGen = gen;
        }

        public RecordTarget Create()
        {
            return new RecordTarget
            {
                PatientRole = _patientRoleGen.Create()
            };
        }
    }
}
