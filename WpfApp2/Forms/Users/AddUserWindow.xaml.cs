using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Models;
using WpfApp2.Security;

namespace WpfApp2.Forms
{
    public partial class AddUserWindow : Window
    {
        private User editingUser;

        public AddUserWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        public AddUserWindow(User user)
        {
            InitializeComponent();
            editingUser = user;
            LoadRoles();
            FillFields();
        }

        public class ComboItem
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public override string ToString()
            {
                return Name;
            }
        }

        private void LoadRoles()
        {
            List<ComboItem> list = new List<ComboItem>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT RoleID, RoleName FROM Roles",
                    con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ComboItem()
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }

            cbRole.ItemsSource = list;
        }

        private void FillFields()
        {
            txtFullName.Text = editingUser.FullName;
            txtLogin.Text = editingUser.Login;
            txtPassword.Password = string.Empty;

            foreach (ComboItem item in cbRole.Items)
            {
                if (item.Id == editingUser.RoleID)
                {
                    cbRole.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            bool passwordRequired = editingUser == null;

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtLogin.Text) ||
                (passwordRequired && string.IsNullOrWhiteSpace(txtPassword.Password)) ||
                cbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля.");
                return;
            }

            ComboItem role = (ComboItem)cbRole.SelectedItem;
            string passwordHash = string.IsNullOrWhiteSpace(txtPassword.Password)
                ? editingUser.PasswordHash
                : PasswordHasher.Hash(txtPassword.Password);

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd;

                if (editingUser == null)
                {
                    cmd = new SqlCommand(@"
INSERT INTO Users
(
    FullName,
    Login,
    PasswordHash,
    RoleID
)
VALUES
(
    @fullname,
    @login,
    @password,
    @role
)", con);
                }
                else
                {
                    cmd = new SqlCommand(@"
UPDATE Users
SET
    FullName = @fullname,
    Login = @login,
    PasswordHash = @password,
    RoleID = @role
WHERE UserID = @id", con);

                    cmd.Parameters.AddWithValue("@id", editingUser.UserID);
                }

                cmd.Parameters.AddWithValue("@fullname", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@role", role.Id);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Данные успешно сохранены.");
            DialogResult = true;
            Close();
        }
    }
}
