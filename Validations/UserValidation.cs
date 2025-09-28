using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Validations
{
    public static class UserValidator
    {
        public static string Validate(User user)
        {
            if (string.IsNullOrEmpty(user.Name))
                return "Ad boş ola bilməz";

            if (user.Name.Length > 50)
                return "Ad 50 simvoldan çox ola bilməz";

            if (string.IsNullOrEmpty(user.Surname))
                return "Soyad boş ola bilməz";

            if (user.Surname.Length > 50)
                return "Soyad 50 simvoldan çox ola bilməz";

            if (string.IsNullOrEmpty(user.Username))
                return "İstifadəçi adı boş ola bilməz";

            if (user.Username.Length > 30)
                return "İstifadəçi adı 30 simvoldan çox ola bilməz";

            if (string.IsNullOrEmpty(user.Email) || !user.Email.Contains("@"))
                return "Düzgün email daxil edin";

            // Role validationu çıxart, çünki Register metodunda sonra təyin olunur
            return null;
        }
    }
}