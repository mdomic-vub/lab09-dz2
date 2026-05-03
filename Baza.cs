using System;

namespace NotesApp {
    static class Baza {
        public static string KonekcijskiString() {
            string server   = Environment.GetEnvironmentVariable("DB_SERVER")   ?? "sql.vub.zone,14330";
            string database = Environment.GetEnvironmentVariable("DB_DATABASE") ?? "Zadaci-1";
            string user     = Environment.GetEnvironmentVariable("DB_USER")     ?? "sa";
            string password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "yFxr3yPRxhc7iOvS8K6ZP2BEiXkP";

            return $"Data Source={server}; Initial Catalog={database}; " +
                   $"User ID={user}; Password={password}; " +
                   $"Encrypt=True; TrustServerCertificate=True";
        }
    }
}
