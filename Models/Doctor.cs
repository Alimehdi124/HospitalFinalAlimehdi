using HospitalFinalAlimehdi.Models;

public class Doctor : BaseModel
{
    public string Specialty { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public int? DepartmentId { get; set; } 
    public Department? Department { get; set; } 

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}