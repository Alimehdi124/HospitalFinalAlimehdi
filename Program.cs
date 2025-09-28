using HospitalFinalAlimehdi.Context;
using HospitalFinalAlimehdi.Models;
using HospitalFinalAlimehdi.Services;
using Microsoft.EntityFrameworkCore;

class Program
{
    static FinalAlimehdiDbContext context = new FinalAlimehdiDbContext();
    static UserService userService = new UserService(context);
    static PatientService patientService = new PatientService(context);
    static DoctorService doctorService = new DoctorService(context);
    static DepartmentService departmentService = new DepartmentService(context);
    static AppointmentService appointmentService = new AppointmentService(context);

    static User currentUser = null;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== XESTEXANA İDARƏETMƏ SİSTEMİ ===");
            Console.WriteLine("1. Qeydiyyat");
            Console.WriteLine("2. Daxil ol");
            Console.WriteLine("3. Çıxış");
            Console.Write("Seçiminizi edin: ");

            var secim = Console.ReadLine();

            switch (secim)
            {
                case "1": Qeydiyyat(); break;
                case "2": DaxilOl(); break;
                case "3": return;
                default: Console.WriteLine("Yanlış seçim!"); Console.ReadKey(); break;
            }
        }
    }

    static void Qeydiyyat()
    {
        Console.Clear();
        Console.WriteLine("=== YENİ İSTİFADƏÇİ QEYDİYYATI ===");

        var user = new User();
        Console.Write("Ad: "); user.Name = Console.ReadLine();
        Console.Write("Soyad: "); user.Surname = Console.ReadLine();
        Console.Write("İstifadəçi adı: "); user.Username = Console.ReadLine();
        Console.Write("Email: "); user.Email = Console.ReadLine();
        Console.Write("Şifrə: "); string sifre = Console.ReadLine();

        Console.WriteLine("Rol seçin:");
        Console.WriteLine("1. Xəstə");
        Console.WriteLine("2. Həkim");
        Console.Write("Seçim: ");
        string roleSecim = Console.ReadLine();

        string role = "";
        if (roleSecim == "1") role = "Patient";
        else if (roleSecim == "2") role = "Doctor";
        else
        {
            Console.WriteLine("Yanlış seçim!");
            Console.ReadKey();
            return;
        }

        var newUser = userService.Register(user, sifre, role);
        if (newUser != null)
        {
            Console.WriteLine("OTP kodu email-ə göndərilir...");

            if (userService.SendOTP(user.Email))
            {
                Console.Write("Email-ə göndərilən OTP kodunu daxil edin: ");
                string otp = Console.ReadLine();

                if (userService.VerifyEmail(user.Email, otp))
                {
                    Console.WriteLine("Email təsdiq edildi! Qeydiyyat tamamlandı.");

                    if (role == "Patient")
                    {
                        var patient = new Patient { UserId = newUser.Id };
                        patientService.Create(patient);
                    }
                    else if (role == "Doctor")
                    {
                        var doctor = new Doctor
                        {
                            UserId = newUser.Id,
                            Specialty = "Ümumi" 
                        };
                        doctorService.Create(doctor);
                    }

                    Console.WriteLine("Profiliniz yaradıldı! Daxil ola bilərsiniz.");
                }
                else
                {
                    Console.WriteLine("OTP doğrulanmadı! Qeydiyyat ləğv edildi.");
                    userService.Delete(newUser.Id);
                }
            }
            else
            {
                Console.WriteLine("OTP göndərilmədi! Qeydiyyat ləğv edildi.");
                userService.Delete(newUser.Id);
            }
        }
        else
        {
            Console.WriteLine("Qeydiyyat zamanı xəta baş verdi!");
        }
        Console.ReadKey();
    }

    static void DaxilOl()
    {
        Console.Clear();
        Console.WriteLine("=== SİSTEMƏ DAXİL OL ===");
        Console.Write("İstifadəçi adı: "); string username = Console.ReadLine();
        Console.Write("Şifrə: "); string sifre = Console.ReadLine();

        currentUser = userService.Login(username, sifre);
        if (currentUser != null)
        {
            Console.WriteLine($"Xoş gəldiniz, {currentUser.Name} {currentUser.Surname} ({currentUser.Role})");
            Console.ReadKey();

            if (currentUser.Role == "Patient")
                PatientMenyu();
            else if (currentUser.Role == "Doctor")
                DoctorMenyu();
            else
                AdminMenyu();
        }
        else
        {
            Console.WriteLine("Giriş uğursuz oldu!");
            Console.ReadKey();
        }
    }

    static void PatientMenyu()
    {
        var patient = patientService.GetByUserId(currentUser.Id);

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== XƏSTƏ MENYU ({currentUser.Name} {currentUser.Surname}) ===");
            Console.WriteLine("1. Mənim qebullarım");
            Console.WriteLine("2. Yeni qəbul almaq");
            Console.WriteLine("3. Həkimlərə bax");
            Console.WriteLine("4. Şöbələrə bax");
            Console.WriteLine("5. Profil məlumatlarım");
            Console.WriteLine("6. Şifrəni dəyiş");
            Console.WriteLine("7. Çıxış");
            Console.Write("Seçim: ");

            switch (Console.ReadLine())
            {
                case "1": XesteQebullari(patient); break;
                case "2": YeniQebulAl(patient); break;
                case "3": ButunHekimler(); break;
                case "4": ButunSobeler(); break;
                case "5": XesteProfil(patient); break;
                case "6": SifreDegistir(); break;
                case "7": currentUser = null; return;
                default: Console.WriteLine("Yanlış seçim!"); Console.ReadKey(); break;
            }
        }
    }

    static void DoctorMenyu()
    {
        var doctor = doctorService.GetByUserId(currentUser.Id);

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== HƏKİM MENYU ({currentUser.Name} {currentUser.Surname}) ===");
            Console.WriteLine("1. Mənim xəstələrim");
            Console.WriteLine("2. Mənim qebullarım");
            Console.WriteLine("3. Yeni qəbul yarat");
            Console.WriteLine("4. Profilimi redaktə et");
            Console.WriteLine("5. Bütün xəstələr");
            Console.WriteLine("6. Şifrəni dəyiş");
            Console.WriteLine("7. Çıxış");
            Console.Write("Seçim: ");

            switch (Console.ReadLine())
            {
                case "1": HekimXesteleri(doctor); break;
                case "2": HekimQebullari(doctor); break;
                case "3": HekimYeniQebul(doctor); break;
                case "4": HekimProfil(doctor); break;
                case "5": ButunXesteler(); break;
                case "6": SifreDegistir(); break;
                case "7": currentUser = null; return;
                default: Console.WriteLine("Yanlış seçim!"); Console.ReadKey(); break;
            }
        }
    }

    static void AdminMenyu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== ADMIN MENYU ===");
            Console.WriteLine("1. İstifadəçi əməliyyatları");
            Console.WriteLine("2. Xəstə əməliyyatları");
            Console.WriteLine("3. Həkim əməliyyatları");
            Console.WriteLine("4. Şöbə əməliyyatları");
            Console.WriteLine("5. Qəbul əməliyyatları");
            Console.WriteLine("6. Çıxış");
            Console.Write("Seçim: ");

            switch (Console.ReadLine())
            {
                case "1": IstifadeciIslemleri(); break;
                case "2": XesteIslemleri(); break;
                case "3": HekimIslemleri(); break;
                case "4": SobeIslemleri(); break;
                case "5": QebulIslemleri(); break;
                case "6": currentUser = null; return;
                default: Console.WriteLine("Yanlış seçim!"); Console.ReadKey(); break;
            }
        }
    }

    static void XesteQebullari(Patient patient)
    {
        Console.Clear();
        Console.WriteLine("=== MƏNİM QEBULLARIM ===");

        var appointments = appointmentService.GetAll()
            .Where(a => a.PatientId == patient.Id).ToList();

        foreach (var a in appointments)
        {
            var doctor = doctorService.GetById(a.DoctorId);
            Console.WriteLine($"{a.AppointmentDate:dd.MM.yyyy HH:mm} - Dr. {doctor?.User.Name} - {a.Description}");
        }
        Console.ReadKey();
    }

    static void YeniQebulAl(Patient patient)
    {
        Console.Clear();
        Console.WriteLine("=== YENİ QƏBUL AL ===");

        var doctors = doctorService.GetAll();
        Console.WriteLine("Mövcud həkimlər:");
        foreach (var d in doctors)
        {
            Console.WriteLine($"{d.Id}. Dr. {d.User.Name} {d.User.Surname} - {d.Specialty}");
        }

        var appointment = new Appointment();
        appointment.PatientId = patient.Id;

        Console.Write("Həkim ID: ");
        if (int.TryParse(Console.ReadLine(), out int doctorId))
            appointment.DoctorId = doctorId;

        Console.Write("Tarix (yyyy-mm-dd hh:mm): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            appointment.AppointmentDate = date;

        Console.Write("Təsvir: ");
        appointment.Description = Console.ReadLine();

        if (appointmentService.Create(appointment) != null)
            Console.WriteLine("Qəbul uğurla yaradıldı!");
        else
            Console.WriteLine("Qəbul yaradılmadı!");

        Console.ReadKey();
    }

    static void ButunHekimler()
    {
        Console.Clear();
        Console.WriteLine("=== BÜTÜN HƏKİMLƏR ===");

        var doctors = doctorService.GetAll();
        foreach (var d in doctors)
        {
            Console.WriteLine($"{d.Id}. Dr. {d.User.Name} {d.User.Surname} - {d.Specialty}");
        }
        Console.ReadKey();
    }

    static void ButunSobeler()
    {
        Console.Clear();
        Console.WriteLine("=== BÜTÜN ŞÖBƏLƏR ===");

        var departments = departmentService.GetAll();
        foreach (var d in departments)
        {
            Console.WriteLine($"{d.Id}. {d.Name}");
        }
        Console.ReadKey();
    }

    static void XesteProfil(Patient patient)
    {
        Console.Clear();
        Console.WriteLine("=== PROFİL MƏLUMATLARI ===");
        Console.WriteLine($"Ad: {currentUser.Name}");
        Console.WriteLine($"Soyad: {currentUser.Surname}");
        Console.WriteLine($"Email: {currentUser.Email}");
        Console.WriteLine($"Qan qrupu: {patient.BloodGroup ?? "Qeyd edilməyib"}");
        Console.WriteLine($"Doğum tarixi: {patient.BirthDate?.ToShortDateString() ?? "Qeyd edilməyib"}");
        Console.ReadKey();
    }

    static void HekimXesteleri(Doctor doctor)
    {
        Console.Clear();
        Console.WriteLine("=== MƏNİM XƏSTƏLƏRİM ===");

        var appointments = appointmentService.GetAll()
            .Where(a => a.DoctorId == doctor.Id).ToList();

        var patientIds = appointments.Select(a => a.PatientId).Distinct();
        foreach (var patientId in patientIds)
        {
            var patient = patientService.GetById(patientId);
            if (patient != null)
            {
                Console.WriteLine($"{patient.Id}. {patient.User.Name} {patient.User.Surname}");
            }
        }
        Console.ReadKey();
    }

    static void HekimQebullari(Doctor doctor)
    {
        Console.Clear();
        Console.WriteLine("=== MƏNİM QEBULLARIM ===");

        var appointments = appointmentService.GetAll()
            .Where(a => a.DoctorId == doctor.Id).ToList();

        foreach (var a in appointments)
        {
            var patient = patientService.GetById(a.PatientId);
            Console.WriteLine($"{a.AppointmentDate:dd.MM.yyyy HH:mm} - {patient?.User.Name} - {a.Description}");
        }
        Console.ReadKey();
    }

    static void HekimYeniQebul(Doctor doctor)
    {
        Console.Clear();
        Console.WriteLine("=== YENİ QƏBUL ===");

        
        var patients = patientService.GetAll();
        if (!patients.Any())
        {
            Console.WriteLine("Heç bir xəstə yoxdur!");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Mövcud xəstələr:");
        foreach (var p in patients)
        {
            Console.WriteLine($"{p.Id}. {p.User.Name} {p.User.Surname}");
        }

        var appointment = new Appointment();
        appointment.DoctorId = doctor.Id;

        Console.Write("Xəstə ID: ");
        if (int.TryParse(Console.ReadLine(), out int patientId))
        {
            var patient = patientService.GetById(patientId);
            if (patient == null)
            {
                Console.WriteLine("Bu ID-də xəstə tapılmadı!");
                Console.ReadKey();
                return;
            }
            appointment.PatientId = patientId;
        }
        else
        {
            Console.WriteLine("Yanlış ID formatı!");
            Console.ReadKey();
            return;
        }

        Console.Write("Tarix (yyyy-mm-dd hh:mm): ");
        if (DateTime.TryParse(Console.ReadLine(), out DateTime date))
            appointment.AppointmentDate = date;
        else
        {
            Console.WriteLine("Yanlış tarix formatı!");
            Console.ReadKey();
            return;
        }

        Console.Write("Təsvir: ");
        appointment.Description = Console.ReadLine();

        if (appointmentService.Create(appointment) != null)
            Console.WriteLine("Qəbul uğurla yaradıldı!");
        else
            Console.WriteLine("Qəbul yaradılmadı!");

        Console.ReadKey();
    }

    static void HekimProfil(Doctor doctor)
    {
        Console.Clear();
        Console.WriteLine("=== PROFİL MƏLUMATLARI ===");
        Console.WriteLine($"Ad: {currentUser.Name}");
        Console.WriteLine($"Soyad: {currentUser.Surname}");
        Console.WriteLine($"Email: {currentUser.Email}");
        Console.WriteLine($"İxtisas: {doctor.Specialty}");
        Console.WriteLine($"Şöbə: {doctor.Department?.Name ?? "Qeyd edilməyib"}");
        Console.ReadKey();
    }

    static void ButunXesteler()
    {
        Console.Clear();
        Console.WriteLine("=== BÜTÜN XƏSTƏLƏR ===");

        var patients = patientService.GetAll();
        if (!patients.Any())
        {
            Console.WriteLine("Heç bir xəstə yoxdur!");
        }
        else
        {
            foreach (var p in patients)
            {
                Console.WriteLine($"{p.Id}. {p.User.Name} {p.User.Surname} - {p.BloodGroup ?? "Qan qrupu yoxdur"}");
            }
        }
        Console.ReadKey();
    }

    static void SifreDegistir()
    {
        Console.Clear();
        Console.WriteLine("=== ŞİFRƏ DƏYİŞ ===");
        Console.Write("Yeni şifrə: ");
        string yeniSifre = Console.ReadLine();

        if (userService.ResetPassword(currentUser.Email, yeniSifre))
            Console.WriteLine("Şifrə uğurla dəyişdirildi!");
        else
            Console.WriteLine("Xəta baş verdi!");
        Console.ReadKey();
    }

    static void IstifadeciIslemleri() { }
    static void XesteIslemleri() { }
    static void HekimIslemleri() {  }
    static void SobeIslemleri() { }
    static void QebulIslemleri() {  }
}