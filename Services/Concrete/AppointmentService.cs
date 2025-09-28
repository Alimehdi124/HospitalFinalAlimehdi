using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Context;

namespace HospitalFinalAlimehdi.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly FinalAlimehdiDbContext _context;

        public AppointmentService(FinalAlimehdiDbContext context)
        {
            _context = context;
        }

        public Appointment Create(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            return appointment;
        }

        public List<Appointment> GetAll()
        {
            return _context.Appointments.Where(a => !a.IsDeleted).ToList();
        }

        public Appointment GetById(int id)
        {
            return _context.Appointments.FirstOrDefault(a => a.Id == id && !a.IsDeleted);
        }

        public bool Delete(int id)
        {
            var appointment = _context.Appointments.Find(id);
            if (appointment == null) return false;

            appointment.IsDeleted = true;
            _context.SaveChanges();
            return true;
        }
    }
}