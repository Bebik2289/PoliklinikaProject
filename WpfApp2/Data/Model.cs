using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace WpfApp2.Data
{
    public class MyContext : DbContext
    {
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Cabinet> Cabinets { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder o)
        {
            o.UseSqlServer(@"Server=DESKTOP-20CD3J1\SQLEXPRESS;Database=PoliklinikaTihona;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    public class Role
    {
        public int Id { get; set; }
        public string Title { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
    }

    public class Cabinet
    {
        public int Id { get; set; }
        public string Number { get; set; }
    }

    public class Doctor
    {
        public int Id { get; set; }
        public string Fio { get; set; }
        public string Specialization { get; set; }
        public int CabinetId { get; set; }
        public virtual Cabinet Cabinet { get; set; }
    }

    public class Patient
    {
        public int Id { get; set; }
        public string Fio { get; set; }
        public string Policy { get; set; }
    }

    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } // Запланировано, Завершено

        public int DoctorId { get; set; }
        public virtual Doctor Doctor { get; set; }

        public int PatientId { get; set; }
        public virtual Patient Patient { get; set; }
    }
}