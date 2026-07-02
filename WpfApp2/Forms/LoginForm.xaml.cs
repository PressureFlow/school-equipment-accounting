using System;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Security;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    public partial class LoginForm : Window
    {
        public LoginForm()
        {
            InitializeComponent();

            try
            {
                DB.EnsureSchema();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных. Проверьте, что база EquipmentAccounting создана и доступна.\n\n" + ex.Message,
                    "Ошибка подключения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(DB.ConnectionString))
            {
                connection.Open();

                string sql = @"
SELECT TOP 1 u.UserID, u.FullName, u.RoleID, r.RoleName, u.PasswordHash
FROM Users u
INNER JOIN Roles r ON u.RoleID = r.RoleID
WHERE u.Login = @login";

                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@login", login);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        ShowLoginError();
                        return;
                    }

                    int userId = reader.GetInt32(0);
                    string fullName = reader.GetString(1);
                    int roleId = reader.GetInt32(2);
                    string roleName = reader.GetString(3);
                    string storedPassword = reader.GetString(4);

                    if (!PasswordHasher.Verify(password, storedPassword))
                    {
                        ShowLoginError();
                        return;
                    }

                    CurrentUser.UserID = userId;
                    CurrentUser.FullName = fullName;
                    CurrentUser.RoleID = roleId;
                    CurrentUser.RoleName = roleName;

                    if (!PasswordHasher.IsHash(storedPassword))
                    {
                        reader.Close();
                        UpdatePasswordHash(connection, userId, password);
                    }
                }
            }

            MainWindow window = new MainWindow();
            window.Show();
            Close();
        }

        private static void UpdatePasswordHash(SqlConnection connection, int userId, string password)
        {
            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET PasswordHash = @password WHERE UserID = @id",
                connection);

            cmd.Parameters.AddWithValue("@password", PasswordHasher.Hash(password));
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }

        private static void ShowLoginError()
        {
            MessageBox.Show(
                "Неверный логин или пароль.",
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
