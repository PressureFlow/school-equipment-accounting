using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    public partial class AddServiceRequestWindow : Window
    {
        private int? editingId = null;

        public AddServiceRequestWindow()
        {
            InitializeComponent();
            LoadEquipment();
        }

        public AddServiceRequestWindow(int id)
        {
            InitializeComponent();
            editingId = id;

            LoadEquipment();
            LoadRequest();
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

        private void LoadEquipment()
        {
            List<ComboItem> list = new List<ComboItem>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT EquipmentID, EquipmentName FROM Equipment ORDER BY EquipmentName",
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

            cbEquipment.ItemsSource = list;
        }

        private void LoadRequest()
        {
            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                string sql = @"
SELECT EquipmentID, ProblemDescription
FROM ServiceRequests
WHERE RequestID = @id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", editingId.Value);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int equipmentId = reader.GetInt32(0);
                    txtDescription.Text = reader.GetString(1);

                    foreach (ComboItem item in cbEquipment.Items)
                    {
                        if (item.Id == equipmentId)
                        {
                            cbEquipment.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cbEquipment.SelectedItem == null)
            {
                MessageBox.Show("Выберите оборудование.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Введите описание проблемы.");
                return;
            }

            ComboItem eq = (ComboItem)cbEquipment.SelectedItem;

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                if (editingId == null)
                {
                    SqlCommand cmd = new SqlCommand(@"
INSERT INTO ServiceRequests
(EquipmentID, UserID, ProblemDescription, Status, CreatedAt)
VALUES
(@eq, @user, @desc, @status, GETDATE());
SELECT CAST(SCOPE_IDENTITY() AS INT)", con);

                    cmd.Parameters.AddWithValue("@eq", eq.Id);
                    cmd.Parameters.AddWithValue("@user", CurrentUser.UserID);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", "Создана");

                    int requestId = (int)cmd.ExecuteScalar();

                    SqlCommand historyCmd = new SqlCommand(@"
INSERT INTO ServiceRequestHistory (RequestID, UserID, ActionDate, ActionName, Comment)
VALUES (@requestId, @historyUser, GETDATE(), N'Создана', @historyComment)", con);

                    historyCmd.Parameters.AddWithValue("@requestId", requestId);
                    historyCmd.Parameters.AddWithValue("@historyUser", CurrentUser.UserID);
                    historyCmd.Parameters.AddWithValue("@historyComment", txtDescription.Text.Trim());
                    historyCmd.ExecuteNonQuery();
                }
                else
                {
                    SqlCommand cmd = new SqlCommand(@"
UPDATE ServiceRequests
SET EquipmentID = @eq,
    ProblemDescription = @desc
WHERE RequestID = @id", con);

                    cmd.Parameters.AddWithValue("@eq", eq.Id);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", editingId.Value);
                    cmd.ExecuteNonQuery();

                    SqlCommand historyCmd = new SqlCommand(@"
INSERT INTO ServiceRequestHistory (RequestID, UserID, ActionDate, ActionName, Comment)
VALUES (@requestId, @historyUser, GETDATE(), N'Отредактирована', @historyComment)", con);

                    historyCmd.Parameters.AddWithValue("@requestId", editingId.Value);
                    historyCmd.Parameters.AddWithValue("@historyUser", CurrentUser.UserID);
                    historyCmd.Parameters.AddWithValue("@historyComment", txtDescription.Text.Trim());
                    historyCmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Данные успешно сохранены.");
            DialogResult = true;
            Close();
        }
    }
}

