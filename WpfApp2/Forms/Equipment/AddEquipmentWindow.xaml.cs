using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using WpfApp2.Database;
using WpfApp2.Models;

namespace WpfApp2.Forms
{
    public partial class AddEquipmentWindow : Window
    {
        private Equipment editingEquipment;

        public AddEquipmentWindow()
        {
            InitializeComponent();
            LoadTypes();
            LoadManufacturers();
            LoadRooms();
            cbStatus.SelectedIndex = 0;
        }

        public AddEquipmentWindow(Equipment equipment)
        {
            InitializeComponent();
            editingEquipment = equipment;
            LoadTypes();
            LoadManufacturers();
            LoadRooms();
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

        private void LoadTypes()
        {
            List<ComboItem> list = new List<ComboItem>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT EquipmentTypeID, TypeName FROM EquipmentTypes",
                    con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ComboItem
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }

            cbType.ItemsSource = list;
        }

        private void LoadManufacturers()
        {
            List<ComboItem> list = new List<ComboItem>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ManufacturerID, ManufacturerName FROM Manufacturers",
                    con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ComboItem
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }

            cbManufacturer.ItemsSource = list;
        }

        private void LoadRooms()
        {
            List<ComboItem> list = new List<ComboItem>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT RoomID, RoomNumber FROM Rooms",
                    con);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ComboItem
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    });
                }
            }

            cbRoom.ItemsSource = list;
        }

        private void FillFields()
        {
            txtInventory.Text = editingEquipment.InventoryNumber;
            txtName.Text = editingEquipment.EquipmentName;
            txtModel.Text = editingEquipment.Model;
            txtSerial.Text = editingEquipment.SerialNumber;
            dpPurchase.SelectedDate = editingEquipment.PurchaseDate;
            dpWarranty.SelectedDate = editingEquipment.WarrantyEndDate;
            txtNotes.Text = editingEquipment.Notes;

            SelectComboItem(cbType, editingEquipment.EquipmentTypeID);
            SelectComboItem(cbManufacturer, editingEquipment.ManufacturerID);
            SelectComboItem(cbRoom, editingEquipment.RoomID);
            SelectStatus(editingEquipment.Status);
        }

        private static void SelectComboItem(ComboBox comboBox, int id)
        {
            foreach (ComboItem item in comboBox.Items)
            {
                if (item.Id == id)
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SelectStatus(string status)
        {
            foreach (ComboBoxItem item in cbStatus.Items)
            {
                if ((string)item.Content == status)
                {
                    cbStatus.SelectedItem = item;
                    return;
                }
            }

            cbStatus.SelectedIndex = 0;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInventory.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                cbType.SelectedItem == null ||
                cbManufacturer.SelectedItem == null ||
                cbRoom.SelectedItem == null ||
                cbStatus.SelectedItem == null)
            {
                MessageBox.Show("Заполните обязательные поля.");
                return;
            }

            ComboItem type = (ComboItem)cbType.SelectedItem;
            ComboItem manufacturer = (ComboItem)cbManufacturer.SelectedItem;
            ComboItem room = (ComboItem)cbRoom.SelectedItem;
            string status = ((ComboBoxItem)cbStatus.SelectedItem).Content.ToString();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd;

                if (editingEquipment == null)
                {
                    cmd = new SqlCommand(@"
INSERT INTO Equipment
(
    InventoryNumber,
    EquipmentName,
    EquipmentTypeID,
    ManufacturerID,
    Model,
    SerialNumber,
    PurchaseDate,
    WarrantyEndDate,
    RoomID,
    Status,
    Notes
)
VALUES
(
    @inv,
    @name,
    @type,
    @manufacturer,
    @model,
    @serial,
    @purchaseDate,
    @warrantyEndDate,
    @room,
    @status,
    @notes
)", con);
                }
                else
                {
                    cmd = new SqlCommand(@"
UPDATE Equipment
SET
    InventoryNumber = @inv,
    EquipmentName = @name,
    EquipmentTypeID = @type,
    ManufacturerID = @manufacturer,
    Model = @model,
    SerialNumber = @serial,
    PurchaseDate = @purchaseDate,
    WarrantyEndDate = @warrantyEndDate,
    RoomID = @room,
    Status = @status,
    Notes = @notes
WHERE EquipmentID = @id", con);

                    cmd.Parameters.AddWithValue("@id", editingEquipment.EquipmentID);
                }

                cmd.Parameters.AddWithValue("@inv", txtInventory.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@type", type.Id);
                cmd.Parameters.AddWithValue("@manufacturer", manufacturer.Id);
                cmd.Parameters.AddWithValue("@model", string.IsNullOrWhiteSpace(txtModel.Text) ? (object)DBNull.Value : txtModel.Text.Trim());
                cmd.Parameters.AddWithValue("@serial", string.IsNullOrWhiteSpace(txtSerial.Text) ? (object)DBNull.Value : txtSerial.Text.Trim());
                cmd.Parameters.AddWithValue("@purchaseDate", dpPurchase.SelectedDate.HasValue ? (object)dpPurchase.SelectedDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@warrantyEndDate", dpWarranty.SelectedDate.HasValue ? (object)dpWarranty.SelectedDate.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@room", room.Id);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Данные успешно сохранены.");
            DialogResult = true;
            Close();
        }
    }
}
