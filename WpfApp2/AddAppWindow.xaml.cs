using System;
using System.Linq;
using System.Windows;
using WpfApp2.Data;

namespace WpfApp2
{
    public partial class AddAppWindow : Window
    {
        public AddAppWindow()
        {
            InitializeComponent();
            MockData();
            cbDoc.ItemsSource = Helper.db.Doctors.ToList();
            cbPat.ItemsSource = Helper.db.Patients.ToList();
            dpDate.SelectedDate = DateTime.Now;
        }

        void MockData()
        {
            if (!Helper.db.Cabinets.Any())
            {
                Helper.db.Cabinets.Add(new Cabinet { Number = "101" });
                Helper.db.Cabinets.Add(new Cabinet { Number = "202" });
                Helper.db.SaveChanges();
            }
            if (!Helper.db.Doctors.Any())
            {
                int cabId = Helper.db.Cabinets.First().Id;
                Helper.db.Doctors.Add(new Doctor { Fio = "Др. Денис", Specialization = "Проктолог", CabinetId = cabId });
                Helper.db.Doctors.Add(new Doctor { Fio = "Др. Сергей", Specialization = "Уролог", CabinetId = cabId });
                Helper.db.Doctors.Add(new Doctor { Fio = "Др. Алепин", Specialization = "Дерматолог", CabinetId = cabId });
                Helper.db.SaveChanges();
            }
            if (!Helper.db.Patients.Any())
            {
                Helper.db.Patients.Add(new Patient { Fio = "Тихонов Т.А.", Policy = "123456" });
                Helper.db.Patients.Add(new Patient { Fio = "Гейпалов С.Д.", Policy = "412123" });
                Helper.db.Patients.Add(new Patient { Fio = "Петросян Э.Т.", Policy = "112356" });
                Helper.db.SaveChanges();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Appointment a = new Appointment();
                a.Date = dpDate.SelectedDate.Value;
                a.Status = "Запланировано"; 
                a.Doctor = cbDoc.SelectedItem as Doctor;
                a.Patient = cbPat.SelectedItem as Patient;

                Helper.db.Appointments.Add(a);
                Helper.db.SaveChanges();
                MessageBox.Show("Запись создана!");
                this.Close();
            }
            catch
            {
                MessageBox.Show("Заполните все поля!");
            }
        }
    }
}