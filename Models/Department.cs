namespace HospitalFinalAlimehdi.Models
{
    public class Department : BaseModel
    {
        public string Name { get; set; }

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}