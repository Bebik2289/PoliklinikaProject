using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using WpfApp2.Data;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Helper.db.Database.EnsureCreated();
            Seed();
        }

        void Seed()
        {
            if (!Helper.db.Roles.Any())
            {
                Helper.db.Roles.Add(new Role { Title = "Администратор" });
                Helper.db.Roles.Add(new Role { Title = "Врач" });
                Helper.db.Roles.Add(new Role { Title = "Пациент" });
                Helper.db.SaveChanges();
            }
            if (!Helper.db.Users.Any())
            {
                Helper.db.Users.Add(new User { Login = "admin", Password = "1", RoleId = 1 });
                Helper.db.Users.Add(new User { Login = "doc", Password = "2", RoleId = 2 });
                Helper.db.Users.Add(new User { Login = "pat", Password = "3", RoleId = 3 });
                Helper.db.SaveChanges();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var u = Helper.db.Users
                .Include(x => x.Role)
                .FirstOrDefault(x => x.Login == txLog.Text && x.Password == txPas.Text);

            if (u != null)
            {
                GlavnoeWindow g = new GlavnoeWindow(u);
                g.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка входа");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            RegWindow r = new RegWindow();
            r.Show();
            this.Close();
        }
    }
}