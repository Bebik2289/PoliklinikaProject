using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.Data;

namespace WpfApp2
{
    public partial class GlavnoeWindow : Window
    {
        private User currentUser;

        public GlavnoeWindow(User u)
        {
            InitializeComponent();
            currentUser = u;
            SetupUI();
            SetupFilters();
        }

        void SetupUI()
        {
            txtUser.Text = $"Вы вошли как: {currentUser.Login} ({currentUser.Role.Title})";

            if (currentUser.Role.Title == "Администратор")
            {
                btnUsers.Visibility = Visibility.Visible;
                btnAdd.Visibility = Visibility.Visible;
            }
            else if (currentUser.Role.Title == "Врач")
            {
                btnUsers.Visibility = Visibility.Collapsed;
                btnAdd.Visibility = Visibility.Visible;
            }
            else if (currentUser.Role.Title == "Пациент")
            {
                btnUsers.Visibility = Visibility.Collapsed;
                btnAdd.Visibility = Visibility.Visible;
            }
        }

        void SetupFilters()
        {
            cbFilter.Items.Add("Все специальности");
            var specs = Helper.db.Doctors.Select(x => x.Specialization).Distinct().ToList();
            foreach (var s in specs)
            {
                cbFilter.Items.Add(s);
            }
            cbFilter.SelectedIndex = 0;

            cbSort.Items.Add("Сначала новые");
            cbSort.Items.Add("Сначала старые");
            cbSort.SelectedIndex = 0;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Update();
        }

        void Update()
        {
            var query = Helper.db.Appointments
                .Include(x => x.Doctor).ThenInclude(d => d.Cabinet)
                .Include(x => x.Patient)
                .AsQueryable();

            if (txtSearch.Text != "")
            {
                query = query.Where(x => x.Doctor.Fio.Contains(txtSearch.Text));
            }

            if (cbFilter.SelectedIndex > 0)
            {
                string spec = cbFilter.SelectedItem.ToString();
                query = query.Where(x => x.Doctor.Specialization == spec);
            }

            if (cbSort.SelectedIndex == 0)
            {
                query = query.OrderByDescending(x => x.Date);
            }
            else
            {
                query = query.OrderBy(x => x.Date);
            }

            grid.ItemsSource = query.ToList();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Update();
        }

        private void cbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void cbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Update();
        }

        private void Button_Click_Users(object sender, RoutedEventArgs e)
        {
            UsersWindow u = new UsersWindow();
            u.ShowDialog();
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            AddAppWindow a = new AddAppWindow();
            a.ShowDialog();
            Update();
        }
    }
}