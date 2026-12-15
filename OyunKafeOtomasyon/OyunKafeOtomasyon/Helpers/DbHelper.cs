using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace OyunKafeOtomasyon.Helpers
{
    /// <summary>
    /// App.config icindeki mevcut OyunKafeConnectionString ayarini kullanarak
    /// yalnizca Stored Procedure tabanli veritabani islemleri yuruten yardimci sinif.
    /// </summary>
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["OyunKafeConnectionString"];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException("App.config içinde 'OyunKafeConnectionString' bağlantı dizesi bulunamadı.");
                }
                return settings.ConnectionString;
            }
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return conn.State == ConnectionState.Open;
                }
            }
            catch (SqlException ex)
            {
                errorMessage = GetSqlErrorMessage(ex, "Veritabanına bağlanılamadı.");
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteStoredProcedure(string spName, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int ExecuteNonQueryStoredProcedure(string spName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static string GetSqlErrorMessage(SqlException ex, string defaultPrefix)
        {
            if (ex == null)
            {
                return defaultPrefix;
            }

            switch (ex.Number)
            {
                case 547:
                    return "Bu kayıt başka bir tabloyla (örneğin Oturumlar) ilişkili olduğu için silinemiyor veya güncellenemiyor.";
                case 2627:
                case 2601:
                    return "Aynı bilgiye sahip bir kayıt zaten sistemde mevcut.";
                case 2812:
                    return "İlgili Stored Procedure veritabanında bulunamadı: " + ex.Message;
                case -1:
                case 2:
                case 53:
                    return "SQL Server sunucusuna ulaşılamadı. SQL Server hizmetinin çalıştığından emin olun.";
                case 4060:
                    return "OyunKafeDB veritabanı açılamadı. Veritabanının kurulu olduğundan emin olun.";
                default:
                    return defaultPrefix + " (" + ex.Message + ")";
            }
        }
    }
}
