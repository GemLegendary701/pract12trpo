using pr12trpo.Models;
using pr12trpo.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr12trpo.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UserService Service { get; set; } = new();
        public MainPage()
        {
            InitializeComponent();
            UsersListView.ItemsSource = Service.Users;
        }
        private void EditUser(object sender, MouseButtonEventArgs e)
        {
            if (UsersListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка");
                return;
            }
            var selectedUser = (User)UsersListView.SelectedItem;
            NavigationService.Navigate(new UserFormPage(selectedUser));
        }
        private void DeleteUser(object sender, EventArgs e)
        {
            if (UsersListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для удаления");
                return;
            }
            var selectedUser = (User)UsersListView.SelectedItem;
            Service.Remove(selectedUser);
            MessageBox.Show("Пользователь удален");
        }
        private void GoToForm(object sender, EventArgs e)
        {
            NavigationService.Navigate(new UserFormPage());
        }
    }
}
