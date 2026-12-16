using Microsoft.Data.SqlClient;

namespace AracKiralamaOtomasyonu
{
    public static class DbHelper
    {
        private static readonly string ConnectionString =
            @"Server=DESKTOP-LN0S01L\SQLEXPRESS;Database=AracKiralamaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}