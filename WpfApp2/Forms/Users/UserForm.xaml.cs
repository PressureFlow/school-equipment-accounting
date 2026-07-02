using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Models;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    public partial class UserForm : Window
    {
        public UserForm()
        {
            InitializeComponent();

            if (!RoleAccess.CanViewUsers)
            {
                MessageBox.Show("Просмотр пользователей доступен только администратору.");
                Close();
                return;
            }

            ApplyRolePermissions();
            LoadUsers();
        }

        private void ApplyRolePermissions()
        {
            bool canManage = RoleAccess.CanManageUsers;

            btnAdd.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadUsers(string search = "")
        {
            List<User> list = new List<User>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                string sql = @"
SELECT
u.UserID,
u.FullName,
u.Login,
u.PasswordHash,
u.RoleID,
r.RoleName
FROM Users u
INNER JOIN Roles r
ON u.RoleID = r.RoleID
WHERE @text = ''
OR u.FullName LIKE @likeText
OR u.Login LIKE @likeText";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@text", search);
                cmd.Parameters.AddWithValue("@likeText", "%" + search + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new User()
                    {
                        UserID = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        Login = reader.GetString(2),
                        PasswordHash = reader.GetString(3),
                        RoleID = reader.GetInt32(4),
                        RoleName = reader.GetString(5)
                    });
                }
            }

            dgUsers.ItemsSource = list;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadUsers();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageUsers)
            {
                MessageBox.Show("У вас нет прав на добавление пользователей.");
                return;
            }

            AddUserWindow window = new AddUserWindow();

            if (window.ShowDialog() == true)
                LoadUsers(txtSearch.Text.Trim());
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageUsers)
            {
                MessageBox.Show("У вас нет прав на изменение пользователей.");
                return;
            }

            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            User user = (User)dgUsers.SelectedItem;
            AddUserWindow window = new AddUserWindow(user);

            if (window.ShowDialog() == true)
                LoadUsers(txtSearch.Text.Trim());
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageUsers)
            {
                MessageBox.Show("У вас нет прав на удаление пользователей.");
                return;
            }

            if (dgUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя.");
                return;
            }

            User user = (User)dgUsers.SelectedItem;

            if (MessageBox.Show("Удалить пользователя?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Users WHERE UserID = @id", con);

                cmd.Parameters.AddWithValue("@id", user.UserID);
                cmd.ExecuteNonQuery();
            }

            LoadUsers(txtSearch.Text.Trim());
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadUsers(txtSearch.Text.Trim());
        }
    }
}
