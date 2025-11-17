using System;
using Cda.Common;

namespace Cda.Header.RecordTarget
{
    public class PatientGenerator
    {
        public Patient Create()
        {
            return new Patient
            {
                Name = new PersonName { Family = "Иванов", Given = { "Иван" } },
                AdministrativeGenderCode = new Code { Code = "1" },
                BirthTime = new Timestamp { Value = "19800101" }
            };
        }
    }
}
