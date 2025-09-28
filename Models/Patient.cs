namespace HospitalFinalAlimehdi.Models
{
    public class Patient : BaseModel
    {
        public string? BloodGroup { get; set; }
        public DateTime? BirthDate { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}