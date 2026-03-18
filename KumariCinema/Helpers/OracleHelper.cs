using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinema.Helpers
{
    /// <summary>
    /// Central Oracle database helper — all pages use this to query Oracle ORCL.
    /// Connection string is read from web.config "OracleDB".
    /// </summary>
    public static class OracleHelper
    {
        private static string ConnStr
        {
            get
            {
                // Explicitly use the Framework version of ConfigurationManager 
                // to avoid ambiguity with modern NuGet versions.
                return System.Configuration.ConfigurationManager
                    .ConnectionStrings["OracleDB"].ConnectionString;
            }
        }

        public static OracleConnection GetConnection()
        {
            var conn = new OracleConnection(ConnStr);
            conn.Open();
            return conn;
        }

        /// <summary>Run a SELECT and return a DataTable.</summary>
        public static DataTable ExecuteQuery(string sql, params OracleParameter[] parameters)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                var adapter = new OracleDataAdapter(cmd);
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>Run INSERT/UPDATE/DELETE and return rows affected.</summary>
        public static int ExecuteNonQuery(string sql, params OracleParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Run a query returning a single value (e.g. COUNT).</summary>
        public static object ExecuteScalar(string sql, params OracleParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new OracleCommand(sql, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }
    }
}
