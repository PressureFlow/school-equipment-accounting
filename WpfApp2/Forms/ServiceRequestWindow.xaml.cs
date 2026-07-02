using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using WpfApp2.Database;
using WpfApp2.Models;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    public partial class ServiceRequestWindow : Window
    {
        public ServiceRequestWindow()
        {
            InitializeComponent();
            ApplyRolePermissions();
            LoadRequests();
        }

        private void ApplyRolePermissions()
        {
            bool canCreate = RoleAccess.CanCreateRequests;
            bool canManage = RoleAccess.CanManageRequests;
            bool canProcess = RoleAccess.CanProcessRequests;

            btnAdd.Visibility = canCreate ? Visibility.Visible : Visibility.Collapsed;
            btnEdit.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            btnTake.Visibility = canProcess ? Visibility.Visible : Visibility.Collapsed;
            btnCloseRequest.Visibility = canProcess ? Visibility.Visible : Visibility.Collapsed;
            txtTechnicianComment.IsEnabled = canProcess;
        }

        private void LoadRequests(string search = "")
        {
            List<ServiceRequestView> list = new List<ServiceRequestView>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                string sql = @"
SELECT sr.RequestID,
       e.EquipmentName,
       sr.ProblemDescription,
       sr.Status,
       u.FullName,
       tech.FullName,
       sr.CreatedAt,
       sr.TakenAt,
       sr.ClosedAt,
       sr.TechnicianComment
FROM ServiceRequests sr
INNER JOIN Equipment e ON sr.EquipmentID = e.EquipmentID
INNER JOIN Users u ON sr.UserID = u.UserID
LEFT JOIN Users tech ON sr.TechnicianID = tech.UserID
WHERE @text = ''
   OR e.EquipmentName LIKE @likeText
   OR sr.ProblemDescription LIKE @likeText
   OR sr.Status LIKE @likeText
   OR u.FullName LIKE @likeText
   OR tech.FullName LIKE @likeText
ORDER BY sr.RequestID DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@text", search);
                cmd.Parameters.AddWithValue("@likeText", "%" + search + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ServiceRequestView
                    {
                        ServiceRequestID = reader.GetInt32(0),
                        EquipmentName = reader.GetString(1),
                        ProblemDescription = reader.GetString(2),
                        Status = reader.GetString(3),
                        CreatedBy = reader.GetString(4),
                        TechnicianName = reader.IsDBNull(5) ? "" : reader.GetString(5),
                        CreatedAt = reader.IsDBNull(6) ? (System.DateTime?)null : reader.GetDateTime(6),
                        TakenAt = reader.IsDBNull(7) ? (System.DateTime?)null : reader.GetDateTime(7),
                        ClosedAt = reader.IsDBNull(8) ? (System.DateTime?)null : reader.GetDateTime(8),
                        TechnicianComment = reader.IsDBNull(9) ? "" : reader.GetString(9)
                    });
                }
            }

            dgRequests.ItemsSource = list;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanCreateRequests)
            {
                MessageBox.Show("У вас нет прав на создание заявок.");
                return;
            }

            AddServiceRequestWindow window = new AddServiceRequestWindow();

            if (window.ShowDialog() == true)
                LoadRequests(txtSearch.Text.Trim());
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageRequests)
            {
                MessageBox.Show("У вас нет прав на редактирование заявок.");
                return;
            }

            ServiceRequestView selected = GetSelectedRequest();
            if (selected == null)
                return;

            AddServiceRequestWindow window = new AddServiceRequestWindow(selected.ServiceRequestID);

            if (window.ShowDialog() == true)
                LoadRequests(txtSearch.Text.Trim());
        }

        private void btnTake_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanProcessRequests)
            {
                MessageBox.Show("У вас нет прав брать заявки в работу.");
                return;
            }

            ServiceRequestView selected = GetSelectedRequest();
            if (selected == null)
                return;

            if (selected.Status == "Завершена")
            {
                MessageBox.Show("Завершенную заявку нельзя взять в работу.");
                return;
            }

            UpdateRequestStatus(selected.ServiceRequestID, "В работе", "");
            LoadRequests(txtSearch.Text.Trim());
        }

        private void btnCloseRequest_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanProcessRequests)
            {
                MessageBox.Show("У вас нет прав закрывать заявки.");
                return;
            }

            ServiceRequestView selected = GetSelectedRequest();
            if (selected == null)
                return;

            if (selected.Status == "Завершена")
            {
                MessageBox.Show("Заявка уже закрыта.");
                return;
            }

            string comment = txtTechnicianComment.Text.Trim();

            if (string.IsNullOrWhiteSpace(comment))
            {
                MessageBox.Show("Введите комментарий техника перед закрытием заявки.");
                return;
            }

            if (MessageBox.Show("Закрыть выбранную заявку?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            UpdateRequestStatus(selected.ServiceRequestID, "Завершена", comment);
            txtTechnicianComment.Text = string.Empty;
            LoadRequests(txtSearch.Text.Trim());
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            ServiceRequestView selected = GetSelectedRequest();
            if (selected == null)
                return;

            MessageBox.Show(
                LoadHistoryText(selected.ServiceRequestID),
                "История заявки",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanManageRequests)
            {
                MessageBox.Show("У вас нет прав на удаление заявок.");
                return;
            }

            ServiceRequestView selected = GetSelectedRequest();
            if (selected == null)
                return;

            if (MessageBox.Show("Удалить выбранную заявку?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                AddHistory(con, selected.ServiceRequestID, "Удалена", "");

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ServiceRequests WHERE RequestID = @id",
                    con);

                cmd.Parameters.AddWithValue("@id", selected.ServiceRequestID);
                cmd.ExecuteNonQuery();
            }

            LoadRequests(txtSearch.Text.Trim());
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            List<ServiceRequestView> requests = dgRequests.ItemsSource as List<ServiceRequestView>;

            if (requests == null || requests.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Экспорт заявок";
            dialog.Filter = "Excel 2003 (*.xls)|*.xls";
            dialog.FileName = "Заявки.xls";

            if (dialog.ShowDialog() != true)
                return;

            ExportRequestsToExcel(dialog.FileName, requests);
            MessageBox.Show("Заявки экспортированы.");
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            LoadRequests(txtSearch.Text.Trim());
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = string.Empty;
            LoadRequests();
        }

        private ServiceRequestView GetSelectedRequest()
        {
            if (dgRequests.SelectedItem == null)
            {
                MessageBox.Show("Выберите заявку.");
                return null;
            }

            return (ServiceRequestView)dgRequests.SelectedItem;
        }

        private void UpdateRequestStatus(int requestId, string status, string comment)
        {
            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                string sql = @"
UPDATE ServiceRequests
SET Status = @status,
    TechnicianID = @technicianId,
    TakenAt = CASE WHEN @status = N'В работе' AND TakenAt IS NULL THEN GETDATE() ELSE TakenAt END,
    ClosedAt = CASE WHEN @status = N'Завершена' THEN GETDATE() ELSE ClosedAt END,
    TechnicianComment = CASE WHEN @status = N'Завершена' THEN @comment ELSE TechnicianComment END
WHERE RequestID = @id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@technicianId", CurrentUser.UserID);
                cmd.Parameters.AddWithValue("@comment", string.IsNullOrWhiteSpace(comment) ? (object)System.DBNull.Value : comment);
                cmd.Parameters.AddWithValue("@id", requestId);
                cmd.ExecuteNonQuery();

                AddHistory(con, requestId, status == "В работе" ? "Взята в работу" : "Закрыта", comment);
            }
        }

        private static void AddHistory(SqlConnection con, int requestId, string actionName, string comment)
        {
            SqlCommand cmd = new SqlCommand(@"
INSERT INTO ServiceRequestHistory (RequestID, UserID, ActionDate, ActionName, Comment)
VALUES (@requestId, @userId, GETDATE(), @actionName, @comment)", con);

            cmd.Parameters.AddWithValue("@requestId", requestId);
            cmd.Parameters.AddWithValue("@userId", CurrentUser.UserID);
            cmd.Parameters.AddWithValue("@actionName", actionName);
            cmd.Parameters.AddWithValue("@comment", string.IsNullOrWhiteSpace(comment) ? (object)System.DBNull.Value : comment);
            cmd.ExecuteNonQuery();
        }

        private string LoadHistoryText(int requestId)
        {
            StringBuilder builder = new StringBuilder();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
SELECT h.ActionDate,
       ISNULL(u.FullName, N''),
       h.ActionName,
       ISNULL(h.Comment, N'')
FROM ServiceRequestHistory h
LEFT JOIN Users u ON h.UserID = u.UserID
WHERE h.RequestID = @id
ORDER BY h.ActionDate", con);

                cmd.Parameters.AddWithValue("@id", requestId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    builder.Append(reader.GetDateTime(0).ToString("dd.MM.yyyy HH:mm"));
                    builder.Append(" - ");
                    builder.Append(reader.GetString(2));

                    if (!string.IsNullOrWhiteSpace(reader.GetString(1)))
                    {
                        builder.Append(" (");
                        builder.Append(reader.GetString(1));
                        builder.Append(")");
                    }

                    if (!string.IsNullOrWhiteSpace(reader.GetString(3)))
                    {
                        builder.AppendLine();
                        builder.Append("Комментарий: ");
                        builder.Append(reader.GetString(3));
                    }

                    builder.AppendLine();
                    builder.AppendLine();
                }
            }

            return builder.Length == 0 ? "История по заявке пока пустая." : builder.ToString();
        }

        private static void ExportRequestsToExcel(string fileName, List<ServiceRequestView> requests)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("<?xml version=\"1.0\"?>");
            builder.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            builder.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
            builder.AppendLine("<Worksheet ss:Name=\"Заявки\"><Table>");
            AppendRow(builder, "ID", "Оборудование", "Описание", "Статус", "Создал", "Техник", "Создана", "В работе", "Закрыта", "Комментарий техника");

            foreach (ServiceRequestView request in requests)
            {
                AppendRow(
                    builder,
                    request.ServiceRequestID.ToString(),
                    request.EquipmentName,
                    request.ProblemDescription,
                    request.Status,
                    request.CreatedBy,
                    request.TechnicianName,
                    FormatDate(request.CreatedAt),
                    FormatDate(request.TakenAt),
                    FormatDate(request.ClosedAt),
                    request.TechnicianComment);
            }

            builder.AppendLine("</Table></Worksheet></Workbook>");
            File.WriteAllText(fileName, builder.ToString(), Encoding.UTF8);
        }

        private static void AppendRow(StringBuilder builder, params string[] values)
        {
            builder.AppendLine("<Row>");

            foreach (string value in values)
            {
                builder.Append("<Cell><Data ss:Type=\"String\">");
                builder.Append(EscapeXml(value));
                builder.AppendLine("</Data></Cell>");
            }

            builder.AppendLine("</Row>");
        }

        private static string FormatDate(System.DateTime? date)
        {
            return date.HasValue ? date.Value.ToString("dd.MM.yyyy HH:mm") : "";
        }

        private static string EscapeXml(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");
        }
    }
}
