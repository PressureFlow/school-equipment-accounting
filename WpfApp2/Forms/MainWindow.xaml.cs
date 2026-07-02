using System.Windows;
using WpfApp2.Forms;
using WpfApp2.Session;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            lblUser.Text = CurrentUser.FullName + " - " + CurrentUser.RoleName;

            btnEquipment.Visibility = RoleAccess.CanViewEquipment
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnRequests.Visibility = RoleAccess.CanViewRequests
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnUsers.Visibility = RoleAccess.CanViewUsers
                ? Visibility.Visible
                : Visibility.Collapsed;

            btnReports.Visibility = RoleAccess.CanViewReports
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            EquipmentForm window = new EquipmentForm();
            window.Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            ServiceRequestWindow window = new ServiceRequestWindow();
            window.Show();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            UserForm window = new UserForm();
            window.Show();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            ReportsForm window = new ReportsForm();
            window.Show();
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
