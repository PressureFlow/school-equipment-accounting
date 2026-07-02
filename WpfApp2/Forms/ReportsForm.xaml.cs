using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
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
using System.Windows.Shapes;
using Microsoft.Win32;
using WpfApp2.Database;
using WpfApp2.Session;

namespace WpfApp2.Forms
{
    /// <summary>
    /// Логика взаимодействия для ReportsForm.xaml
    /// </summary>
    public partial class ReportsForm : Window
    {
        private DataTable currentReportTable;
        private bool isInitialized;

        public ReportsForm()
        {
            InitializeComponent();

            if (!RoleAccess.CanViewReports)
            {
                MessageBox.Show("Просмотр отчетов недоступен для вашей роли.");
                Close();
                return;
            }

            cbReport.Items.Add("Оборудование");
            cbReport.Items.Add("Заявки");
            cbReport.Items.Add("История ремонтов");
            cbReport.Items.Add("Оборудование по кабинетам");
            cbReport.Items.Add("Неисправное оборудование");

            cbReport.SelectedIndex = 0;
            ApplyRolePermissions();
            isInitialized = true;
            ShowReport(GetReportSql(cbReport.SelectedIndex));
        }

        private void ApplyRolePermissions()
        {
            btnCreate.IsEnabled = RoleAccess.CanCreateReports;
            cbReport.IsEnabled = true;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!RoleAccess.CanCreateReports)
            {
                MessageBox.Show("Составлять отчеты может только техник.");
                return;
            }

            ShowReport(GetReportSql(cbReport.SelectedIndex));
        }

        private void cbReport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!isInitialized)
                return;

            ShowReport(GetReportSql(cbReport.SelectedIndex));
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            if (currentReportTable == null || currentReportTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Экспорт отчета";
            dialog.Filter = "Excel 2003 (*.xls)|*.xls";
            dialog.FileName = "Отчет.xls";

            if (dialog.ShowDialog() != true)
                return;

            ExportReportToExcel(dialog.FileName, currentReportTable);
            MessageBox.Show("Отчет экспортирован.");
        }

        private string GetReportSql(int reportIndex)
        {
            switch (reportIndex)
            {
                case 0:
                    return @"
SELECT
e.InventoryNumber AS 'Инв. номер',
e.EquipmentName AS 'Оборудование',
t.TypeName AS 'Тип',
m.ManufacturerName AS 'Производитель',
r.RoomNumber AS 'Кабинет',
e.Status AS 'Статус'

FROM Equipment e

INNER JOIN EquipmentTypes t
ON e.EquipmentTypeID=t.EquipmentTypeID

INNER JOIN Manufacturers m
ON e.ManufacturerID=m.ManufacturerID

INNER JOIN Rooms r
ON e.RoomID=r.RoomID";

                case 1:

                    return @"
SELECT
sr.RequestID AS '№ заявки',
e.EquipmentName AS 'Оборудование',
u.FullName AS 'Пользователь',
sr.ProblemDescription AS 'Описание',
sr.Status AS 'Статус'

FROM ServiceRequests sr

INNER JOIN Equipment e
ON sr.EquipmentID=e.EquipmentID

INNER JOIN Users u
ON sr.UserID=u.UserID";

                case 2:

                    return @"
SELECT
mh.MaintenanceID AS '№',

e.EquipmentName AS 'Оборудование',

u.FullName AS 'Техник',

mh.WorkDescription AS 'Работы',

mh.Result AS 'Результат'

FROM MaintenanceHistory mh

INNER JOIN ServiceRequests sr
ON mh.RequestID=sr.RequestID

INNER JOIN Equipment e
ON sr.EquipmentID=e.EquipmentID

INNER JOIN Users u
ON mh.TechnicianID=u.UserID";

                case 3:

                    return @"
SELECT
r.RoomNumber AS 'Кабинет',

e.InventoryNumber AS 'Инвентарный номер',

e.EquipmentName AS 'Оборудование',

t.TypeName AS 'Тип',

e.Status AS 'Статус'

FROM Equipment e

INNER JOIN Rooms r
ON e.RoomID=r.RoomID

INNER JOIN EquipmentTypes t
ON e.EquipmentTypeID=t.EquipmentTypeID

ORDER BY r.RoomNumber";

                case 4:

                    return @"
SELECT
e.InventoryNumber AS 'Инвентарный номер',

e.EquipmentName AS 'Оборудование',

r.RoomNumber AS 'Кабинет',

sr.ProblemDescription AS 'Проблема',

sr.Status AS 'Статус'

FROM Equipment e

INNER JOIN Rooms r
ON e.RoomID=r.RoomID

INNER JOIN ServiceRequests sr
ON e.EquipmentID=sr.EquipmentID

WHERE sr.Status<>'Завершена'";
            }

            return "";
        }

        private void ShowReport(string sql)
        {
            DataTable table = new DataTable();

            using (SqlConnection con =
                new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, con);

                adapter.Fill(table);
            }

            currentReportTable = table;
            dgReport.ItemsSource = table.DefaultView;
        }

        private static void ExportReportToExcel(string fileName, DataTable table)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("<?xml version=\"1.0\"?>");
            builder.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            builder.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
            builder.AppendLine("<Worksheet ss:Name=\"Отчет\"><Table>");

            builder.AppendLine("<Row>");
            foreach (DataColumn column in table.Columns)
            {
                AppendCell(builder, column.ColumnName);
            }
            builder.AppendLine("</Row>");

            foreach (DataRow row in table.Rows)
            {
                builder.AppendLine("<Row>");
                foreach (object item in row.ItemArray)
                {
                    AppendCell(builder, item == null ? "" : item.ToString());
                }
                builder.AppendLine("</Row>");
            }

            builder.AppendLine("</Table></Worksheet></Workbook>");
            File.WriteAllText(fileName, builder.ToString(), Encoding.UTF8);
        }

        private static void AppendCell(StringBuilder builder, string value)
        {
            builder.Append("<Cell><Data ss:Type=\"String\">");
            builder.Append(EscapeXml(value));
            builder.AppendLine("</Data></Cell>");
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
