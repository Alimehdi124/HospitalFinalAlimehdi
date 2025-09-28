using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Context;

namespace HospitalFinalAlimehdi.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly FinalAlimehdiDbContext _context;

        public DepartmentService(FinalAlimehdiDbContext context)
        {
            _context = context;
        }

        public Department Create(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
            return department;
        }

        public List<Department> GetAll()
        {
            return _context.Departments.Where(d => !d.IsDeleted).ToList();
        }

        public Department GetById(int id)
        {
            return _context.Departments.FirstOrDefault(d => d.Id == id && !d.IsDeleted);
        }

        public bool Delete(int id)
        {
            var department = _context.Departments.Find(id);
            if (department == null) return false;

            department.IsDeleted = true;
            _context.SaveChanges();
            return true;
        }
    }
}