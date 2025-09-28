using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Services
{
    public interface IDepartmentService
    {
        Department Create(Department department);
        List<Department> GetAll();
        Department GetById(int id);
        bool Delete(int id);
    }
}