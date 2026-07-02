using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Forms;
using WpfApp2.Models;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    public partial class EquipmentForm : Window
    {
        public EquipmentForm()
        {
            InitializeComponent();

            if (!RoleAccess.CanViewEquipment)
            {
                MessageBox.Show("Просмотр оборудования недоступен для вашей роли.");
                Close();
                return;
            }

            ApplyRolePermissions();
            LoadEquipment();
        }

        private void ApplyRolePermissions()
        {
            bool canManage = RoleAccess.CanManageEquipment;

            btnAdd.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadEquipment(string search = "")
        {
            List<Equipment> list = new List<Equipment>();

            using (SqlConnection connection = new SqlConnection(DB.ConnectionString))
            {
                connection.Open();

                string sql = @"
SELECT
    e.EquipmentID,
    e.InventoryNumber,
    e.EquipmentName,
    e.EquipmentTypeID,
    et.TypeName,
    e.ManufacturerID,
    m.ManufacturerName,
    e.Model,
    e.SerialNumber,
    e.PurchaseDate,
    e.WarrantyEndDate,
    e.RoomID,
    r.RoomNumber,
    e.Status,
    e.Notes
FROM Equipment e
INNER JOIN EquipmentTypes et ON e.EquipmentTypeID = et.EquipmentTypeID
INNER JOIN Manufacturers m ON e.ManufacturerID = m.ManufacturerID
INNER JOIN Rooms r ON e.RoomID = r.RoomID
WHERE @text = ''
OR e.EquipmentName LIKE @likeText
OR e.InventoryNumber LIKE @likeText
OR e.SerialNumber LIKE @likeText";

                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@text", search);
                cmd.Parameters.AddWithValue("@likeText", "%" + search + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Equipment
                    {
                        EquipmentID = reader.GetInt32(0),
                        InventoryNumber = reader.GetString(1),
                        EquipmentName = reader.GetString(2),
                        EquipmentTypeID = reader.GetInt32(3),
                        TypeName = reader.GetString(4),
                        ManufacturerID = reader.GetInt32(5),
                        ManufacturerName = reader.GetString(6),
                        Model = reader.IsDBNull(7) ? "" : reader.GetString(7),
                        SerialNumber = reader.IsDBNull(8) ? "" : reader.GetString(8),
                        PurchaseDate = reader.IsDBNull(9) ? (System.DateTime?)null : reader.GetDateTime(9),
                        WarrantyEndDate = reader.IsDBNull(10) ? (System.DateTime?)null : reader.GetDateTime(10),
                        RoomID = reader.GetInt32(11),
                        RoomNumber = reader.GetString(12),
                        Status = reader.GetString(13),
                        Notes = reader.IsDBNull(14) ? "" : reader.GetString(14)
                    });
                }
            }

            dgEquipment.ItemsSource = list;
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadEquipment();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageEquipment)
            {
                MessageBox.Show("У вас нет прав на добавление оборудования.");
                return;
            }

            AddEquipmentWindow window = new AddEquipmentWindow();

            if (window.ShowDialog() == true)
                LoadEquipment(txtSearch.Text.Trim());
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageEquipment)
            {
                MessageBox.Show("У вас нет прав на удаление оборудования.");
                return;
            }

            if (dgEquipment.SelectedItem == null)
            {
                MessageBox.Show("Выберите оборудование.");
                return;
            }

            Equipment equipment = (Equipment)dgEquipment.SelectedItem;

            MessageBoxResult result = MessageBox.Show(
                "Удалить выбранное оборудование?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.No)
                return;

            using (SqlConnection connection = new SqlConnection(DB.ConnectionString))
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Equipment WHERE EquipmentID = @id",
                    connection);

                cmd.Parameters.AddWithValue("@id", equipment.EquipmentID);
                cmd.ExecuteNonQuery();
            }

            LoadEquipment(txtSearch.Text.Trim());
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageEquipment)
            {
                MessageBox.Show("У вас нет прав на изменение оборудования.");
                return;
            }

            if (dgEquipment.SelectedItem == null)
            {
                MessageBox.Show("Выберите оборудование.");
                return;
            }

            Equipment selectedEquipment = (Equipment)dgEquipment.SelectedItem;
            AddEquipmentWindow window = new AddEquipmentWindow(selectedEquipment);

            if (window.ShowDialog() == true)
                LoadEquipment(txtSearch.Text.Trim());
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadEquipment(txtSearch.Text.Trim());
        }
    }
}
