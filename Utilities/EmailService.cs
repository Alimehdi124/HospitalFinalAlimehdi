using System.Net;
using System.Net.Mail;

namespace HospitalFinalAlimehdi.Utilities
{
    public static class EmailService
    {
        public static bool SendOTPEmail(string email, string otpCode)
        {
            try
            {
                var fromAddress = new MailAddress("babalialimehdi10@gmail.com", "Hospital System");
                var toAddress = new MailAddress(email);
                const string fromPassword = "aruu txpi gvxj kmcs";
                const string subject = "OTP Kodu - Xestexana Sistemi";
                string body = $@"
Salam,

Xestexana sistemine giriş üçün OTP kodunuz: 
<strong>{otpCode}</strong>

Bu kod 10 dəqiqə ərzində etibarlıdır.

Hörmətlə,
Xestexana İdarəetme Sistemi";

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                })
                {
                    smtp.Send(message);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Email göndərmə xətası: " + ex.Message);
                return false;
            }
        }
    }
}