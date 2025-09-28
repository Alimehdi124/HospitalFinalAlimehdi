using HospitalFinalAlimehdi.Models;

namespace HospitalFinalAlimehdi.Services
{
    public interface IUserService
    {
        User Register(User user, string password, string role);
        User Login(string username, string password);
        bool SendOTP(string email);
        bool VerifyEmail(string email, string otp);
        bool ResetPassword(string email, string newPassword);
        List<User> GetAll();
        User GetById(int id);
        bool Delete(int id);
        User GetByEmail(string email);
        User GetByUsername(string username);
    }
}