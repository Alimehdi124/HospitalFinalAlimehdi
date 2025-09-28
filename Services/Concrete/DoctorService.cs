using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Context;

namespace HospitalFinalAlimehdi.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly FinalAlimehdiDbContext _context;

        public DoctorService(FinalAlimehdiDbContext context)
        {
            _context = context;
        }

        public Doctor Create(Doctor doctor)
        {
            var user = _context.Users.Find(doctor.UserId);
            if (user == null || user.Role != "Doctor")
            {
                Console.WriteLine("Xəta: Bu istifadəçi həkim deyil!");
                return null;
            }

            _context.Doctors.Add(doctor);
            _context.SaveChanges();
            return doctor;
        }
        public List<Doctor> GetAll()
        {
            return _context.Doctors.Where(d => !d.IsDeleted).ToList();
        }

        public Doctor GetById(int id)
        {
            return _context.Doctors.FirstOrDefault(d => d.Id == id && !d.IsDeleted);
        }

        public bool Delete(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null) return false;

            doctor.IsDeleted = true;
            _context.SaveChanges();
            return true;
        }
        public Doctor GetByUserId(int userId)
        {
            return _context.Doctors.FirstOrDefault(d => d.UserId == userId && !d.IsDeleted);
        }
    }
}