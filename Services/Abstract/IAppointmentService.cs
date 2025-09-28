using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Services
{
    public interface IAppointmentService
    {
        Appointment Create(Appointment appointment);
        List<Appointment> GetAll();
        Appointment GetById(int id);
        bool Delete(int id);
    }
}