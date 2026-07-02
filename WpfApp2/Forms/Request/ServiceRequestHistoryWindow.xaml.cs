using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows;
using WpfApp2.Database;
using WpfApp2.Models;

namespace WpfApp2.Forms
{
    public partial class ServiceRequestHistoryWindow : Window
    {
        private readonly int requestId;

        public ServiceRequestHistoryWindow(int requestId)
        {
            InitializeComponent();
            this.requestId = requestId;
            LoadHistory();
        }

        private void LoadHistory()
        {
            List<ServiceRequestHistoryView> list = new List<ServiceRequestHistoryView>();

            using (SqlConnection con = new SqlConnection(DB.ConnectionString))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
SELECT h.ActionDate,
       ISNULL(u.FullName, '') AS UserName,
       h.ActionName,
       ISNULL(h.Comment, '') AS Comment
FROM ServiceRequestHistory h
LEFT JOIN Users u ON h.UserID = u.UserID
WHERE h.RequestID = @id
ORDER BY h.ActionDate", con);

                cmd.Parameters.AddWithValue("@id", requestId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new ServiceRequestHistoryView
                    {
                        ActionDate = reader.GetDateTime(0),
                        UserName = reader.GetString(1),
                        ActionName = reader.GetString(2),
                        Comment = reader.GetString(3)
                    });
                }
            }

            dgHistory.ItemsSource = list;
        }
    }
}
