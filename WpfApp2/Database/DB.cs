using System.Data.SqlClient;
using System.Configuration;

namespace WpfApp2.Database
{
    public static class DB
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["EquipmentAccounting"].ConnectionString; }
        }

        public static void EnsureSchema()
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('Equipment', 'U') IS NOT NULL AND COL_LENGTH('Equipment', 'SerialNumber') IS NULL
    ALTER TABLE Equipment ADD SerialNumber NVARCHAR(100) NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('Equipment', 'U') IS NOT NULL AND COL_LENGTH('Equipment', 'PurchaseDate') IS NULL
    ALTER TABLE Equipment ADD PurchaseDate DATE NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('Equipment', 'U') IS NOT NULL AND COL_LENGTH('Equipment', 'WarrantyEndDate') IS NULL
    ALTER TABLE Equipment ADD WarrantyEndDate DATE NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('Equipment', 'U') IS NOT NULL AND COL_LENGTH('Equipment', 'Notes') IS NULL
    ALTER TABLE Equipment ADD Notes NVARCHAR(MAX) NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL AND COL_LENGTH('ServiceRequests', 'CreatedAt') IS NULL
    ALTER TABLE ServiceRequests ADD CreatedAt DATETIME NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL AND COL_LENGTH('ServiceRequests', 'TakenAt') IS NULL
    ALTER TABLE ServiceRequests ADD TakenAt DATETIME NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL AND COL_LENGTH('ServiceRequests', 'ClosedAt') IS NULL
    ALTER TABLE ServiceRequests ADD ClosedAt DATETIME NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL AND COL_LENGTH('ServiceRequests', 'TechnicianComment') IS NULL
    ALTER TABLE ServiceRequests ADD TechnicianComment NVARCHAR(MAX) NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL AND COL_LENGTH('ServiceRequests', 'TechnicianID') IS NULL
    ALTER TABLE ServiceRequests ADD TechnicianID INT NULL");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequests', 'U') IS NOT NULL
BEGIN
    UPDATE ServiceRequests
    SET CreatedAt = GETDATE()
    WHERE CreatedAt IS NULL
END");

                ExecuteNonQuery(connection, @"
IF OBJECT_ID('ServiceRequestHistory', 'U') IS NULL
BEGIN
    CREATE TABLE ServiceRequestHistory
    (
        HistoryID INT IDENTITY(1,1) PRIMARY KEY,
        RequestID INT NOT NULL,
        UserID INT NULL,
        ActionDate DATETIME NOT NULL DEFAULT GETDATE(),
        ActionName NVARCHAR(100) NOT NULL,
        Comment NVARCHAR(MAX) NULL
    )
END");
            }
        }

        private static void ExecuteNonQuery(SqlConnection connection, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
