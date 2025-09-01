using System;

namespace ContextDBConnect.DBConfigConnect
{
    public static class DatabaseConfig
    {
        public static string ConnectionString =>
            "Server=WNOFFICE01\\SQLEXPRESS;Database=InterLogis;Trusted_Connection=True;TrustServerCertificate=True;";
    }
}
