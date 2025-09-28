using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Context;

namespace HospitalFinalAlimehdi.Services
{
    public class PatientService : IPatientService
    {
        private readonly FinalAlimehdiDbContext _context;

        public PatientService(FinalAlimehdiDbContext context)
        {
            _context = context;
        }

        public Patient Create(Patient patient)
        {
            var user = _context.Users.Find(patient.UserId);
            if (user == null || user.Role != "Patient")
            {
                Console.WriteLine("Xəta: Bu istifadəçi xəstə deyil!");
                return null;
            }

            _context.Patients.Add(patient);
            _context.SaveChanges();
            return patient;
        }
        public List<Patient> GetAll()
        {
            return _context.Patients.Where(p => !p.IsDeleted).ToList();
        }

        public Patient GetById(int id)
        {
            return _context.Patients.FirstOrDefault(p => p.Id == id && !p.IsDeleted);
        }

        public bool Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null) return false;

            patient.IsDeleted = true;
            _context.SaveChanges();
            return true;
        }
        public Patient GetByUserId(int userId)
        {
            return _context.Patients.FirstOrDefault(p => p.UserId == userId && !p.IsDeleted);
        }
    }
}