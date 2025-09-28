using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Services
{
    public interface IPatientService
    {
        Patient Create(Patient patient);
        List<Patient> GetAll();
        Patient GetById(int id);
        bool Delete(int id);
        Patient GetByUserId(int userId);
    }
}