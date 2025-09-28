using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Validations
{
    public static class DepartmentValidator
    {
        public static string Validate(Department department)
        {
            if (string.IsNullOrEmpty(department.Name))
                return "Şöbə adı boş ola bilməz";

            if (department.Name.Length > 100)
                return "Şöbə adı 100 simvoldan çox ola bilməz";

            return null;
        }
    }
}