using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using WpfApp2.Data;

namespace WpfApp2
{
    public partial class UsersWindow : Window
    {
        public UsersWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Load();
        }

        void Load()
        {
            gridUsers.ItemsSource = Helper.db.Users.Include(x => x.Role).ToList();

            cbRoles.ItemsSource = Helper.db.Roles.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var u = gridUsers.SelectedItem as User;
            var r = cbRoles.SelectedItem as Role;

            if (u != null && r != null)
            {
                u.Role = r;
                Helper.db.SaveChanges();
                Load();
                MessageBox.Show("Роль изменена");
            }
            else
            {
                MessageBox.Show("Выберите пользователя и роль из списка!");
            }
        }
    }
}