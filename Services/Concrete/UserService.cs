using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Context;
using HospitalFinalAlimehdi.Utilities;
using HospitalFinalAlimehdi.Validations;

namespace HospitalFinalAlimehdi.Services
{
    public class UserService : IUserService
    {
        private readonly FinalAlimehdiDbContext _context;

        public UserService(FinalAlimehdiDbContext context)
        {
            _context = context;
        }

        public User Register(User user, string password, string role)
        {
            try
            {
                var error = UserValidator.Validate(user);
                if (error != null)
                {
                    Console.WriteLine("Validation xətası: " + error);
                    return null;
                }

                if (role != "Patient" && role != "Doctor")
                {
                    Console.WriteLine("Role yalnız 'Patient' və ya 'Doctor' ola bilər!");
                    return null;
                }

                if (_context.Users.Any(u => u.Email == user.Email))
                {
                    Console.WriteLine("Bu email artıq istifadə olunub!");
                    return null;
                }

                if (_context.Users.Any(u => u.Username == user.Username))
                {
                    Console.WriteLine("Bu istifadəçi adı artıq istifadə olunub!");
                    return null;
                }

                
                user.PasswordHash = PasswordHasher.HashPassword(password);
                user.Role = role;
                user.OTP = new Random().Next(100000, 999999).ToString();
                user.OTPExpiry = DateTime.Now.AddMinutes(10);

                _context.Users.Add(user);
                _context.SaveChanges();

                Console.WriteLine("İstifadəçi qeydiyyatdan keçdi! OTP: " + user.OTP);
                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Qeydiyyat xətası: " + ex.Message);
                return null;
            }
        }

        public User Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username && !u.IsDeleted);
            if (user == null)
            {
                Console.WriteLine("İstifadəçi adı tapılmadı!");
                return null;
            }

            if (PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                Console.WriteLine("Giriş uğurlu! Rol: " + user.Role);
                return user;
            }

            Console.WriteLine("Şifrə yanlışdır!");
            return null;
        }

        public bool SendOTP(string email)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
                if (user == null)
                {
                    Console.WriteLine("Bu email ilə istifadəçi tapılmadı!");
                    return false;
                }

                var otp = new Random().Next(100000, 999999).ToString();

                bool emailSent = EmailService.SendOTPEmail(email, otp);

                if (emailSent)
                {
                    user.OTP = otp;
                    user.OTPExpiry = DateTime.Now.AddMinutes(10);
                    _context.SaveChanges();
                    Console.WriteLine("OTP kodunuz email-ə göndərildi!");
                    return true;
                }
                else
                {
                    Console.WriteLine("Email göndərilmədi!");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("OTP göndərmə xətası: " + ex.Message);
                return false;
            }
        }

        public bool VerifyEmail(string email, string otp)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                Console.WriteLine("İstifadəçi tapılmadı!");
                return false;
            }

            if (user.OTP == otp && user.OTPExpiry > DateTime.Now)
            {
                user.OTP = null;
                user.OTPExpiry = null;
                user.IsActive = true;
                _context.SaveChanges();
                Console.WriteLine("Email uğurla təsdiqləndi!");
                return true;
            }
            else
            {
                Console.WriteLine("OTP kodu yanlışdır və ya vaxtı bitib!");
                return false;
            }
        }

        public bool ResetPassword(string email, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null)
            {
                Console.WriteLine("İstifadəçi tapılmadı!");
                return false;
            }

            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            user.OTP = null;
            user.OTPExpiry = null;
            _context.SaveChanges();

            Console.WriteLine("Şifrə uğurla yeniləndi!");
            return true;
        }

        public List<User> GetAll()
        {
            return _context.Users.Where(u => !u.IsDeleted).ToList();
        }

        public User GetById(int id)
        {
            return _context.Users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
        }

        public bool Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null)
            {
                Console.WriteLine("İstifadəçi tapılmadı!");
                return false;
            }

            user.IsDeleted = true;
            user.UpdatedDate = DateTime.Now;
            _context.SaveChanges();

            Console.WriteLine("İstifadəçi silindi!");
            return true;
        }

        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && !u.IsDeleted);
        }
    }
}