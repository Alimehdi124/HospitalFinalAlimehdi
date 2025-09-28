namespace HospitalFinalAlimehdi.Models
{
    public class Appointment : BaseModel
    {
        public DateTime AppointmentDate { get; set; }
        public string Description { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }
    }
}