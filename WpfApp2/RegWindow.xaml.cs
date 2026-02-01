using System.Linq;
using System.Windows;
using WpfApp2.Data;

namespace WpfApp2
{
    public partial class RegWindow : Window
    {
        public RegWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (t1.Text != "" && t2.Text != "")
            {
                User u = new User();
                u.Login = t1.Text;
                u.Password = t2.Text;

                var role = Helper.db.Roles.FirstOrDefault(x => x.Title == "Пациент");
                u.RoleId = role.Id;

                Helper.db.Users.Add(u);
                Helper.db.SaveChanges();
                MessageBox.Show("Успешно!");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            MainWindow m = new MainWindow();
            m.Show();
            this.Close();
        }
    }
}