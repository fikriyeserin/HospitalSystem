using HospitalAppointmentSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointmentSystem.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext db)
    {
        EnsureAdminColumnExists(db);

        if (!db.Doctors.Any())
        {
            db.Doctors.AddRange(
                new Doctor { FullName = "Dr. Ayşe Demir", Specialty = "Cardiology", HospitalName = "CET Hospital", Biography = "Heart and circulation diseases specialist.", ImageUrl = "/images/doctors/Ayse.jpg" },
                new Doctor { FullName = "Dr. Mehmet Kaya", Specialty = "Dermatology", HospitalName = "CET Hospital", Biography = "Skin diseases and cosmetic dermatology specialist.", ImageUrl = "/images/doctors/Mehmet.jpg" },
                new Doctor { FullName = "Dr. Elif Şahin", Specialty = "Neurology", HospitalName = "CET Hospital", Biography = "Headache, migraine and nervous system disorders specialist.", ImageUrl = "/images/doctors/Elif.jpg" },
                new Doctor { FullName = "Dr. Can Yılmaz", Specialty = "Orthopedics", HospitalName = "CET Hospital", Biography = "Bone, joint and sports injuries specialist.", ImageUrl = "/images/doctors/Can.jpg" }
            );
        }

        foreach (var doctor in db.Doctors)
        {
            doctor.HospitalName = "CET Hospital";
            doctor.ImageUrl ??= doctor.FullName switch
            {
                "Dr. Ayşe Demir" => "/images/doctors/Ayse.jpg",
                "Dr. Mehmet Kaya" => "/images/doctors/Mehmet.jpg",
                "Dr. Elif Şahin" => "/images/doctors/Elif.jpg",
                "Dr. Can Yılmaz" => "/images/doctors/Can.jpg",
                _ => "/images/doctors/default.svg"
            };
        }

        var hasher = new PasswordHasher<AppUser>();

        if (!db.AppUsers.Any(u => u.Email == "test@hospital.com"))
        {
            var user = new AppUser { FullName = "Test User", Email = "test@hospital.com", IsAdmin = false };
            user.PasswordHash = hasher.HashPassword(user, "Test123!");
            db.AppUsers.Add(user);
        }

        if (!db.AppUsers.Any(u => u.Email == "admin@hospital.com"))
        {
            var admin = new AppUser { FullName = "Admin User", Email = "admin@hospital.com", IsAdmin = true };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");
            db.AppUsers.Add(admin);
        }

        db.SaveChanges();
    }

    private static void EnsureAdminColumnExists(ApplicationDbContext db)
    {
        var connection = db.Database.GetDbConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('AppUsers')";
        using var reader = command.ExecuteReader();

        var hasColumn = false;
        while (reader.Read())
        {
            if (reader.GetString(1) == "IsAdmin")
            {
                hasColumn = true;
                break;
            }
        }
        reader.Close();

        if (!hasColumn)
        {
            db.Database.ExecuteSqlRaw("ALTER TABLE AppUsers ADD COLUMN IsAdmin INTEGER NOT NULL DEFAULT 0");
        }

        connection.Close();
    }
}
