using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Services
{
    public interface IDoctorService
    {
        Doctor Create(Doctor doctor);
        List<Doctor> GetAll();
        Doctor GetById(int id);
        bool Delete(int id);
        Doctor GetByUserId(int userId);
    }
}