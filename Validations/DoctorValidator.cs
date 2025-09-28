using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Validations
{
    public static class DoctorValidator
    {
        public static string Validate(Doctor doctor)
        {
            if (string.IsNullOrEmpty(doctor.Specialty))
                return "İxtisas boş ola bilməz";

            if (doctor.Specialty.Length > 100)
                return "İxtisas 100 simvoldan çox ola bilməz";

            return null;
        }
    }
}