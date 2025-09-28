using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Validations
{
    public static class AppointmentValidator
    {
        public static string Validate(Appointment appointment)
        {
            if (appointment.AppointmentDate <= DateTime.Now)
                return "Qəbul tarixi gələcək tarix olmalıdır";

            if (appointment.Description?.Length > 500)
                return "Təsvir 500 simvoldan çox ola bilməz";

            return null;
        }
    }
}