using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POSAssign
{
    public class POSCls : IDisposable
    {
        private SqlConnection _conn;
        private bool _disposed;
        private readonly string ConnectionStr =
            "Server=MOSES-PC\\SQLEXPRESS;Database=POSAssign;User ID=sa;Password=musathejackel;";

        public SqlConnection DBConnection()
        {
            if (_conn == null)
                _conn = new SqlConnection(ConnectionStr);

            if (_conn.State == ConnectionState.Closed)
                _conn.Open();

            return _conn;
        }

        public DataTable ExecuteQry(SqlCommand sqlCmd)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection sqlConn = DBConnection())
                {
                    sqlCmd.Connection = sqlConn;

                    if (sqlCmd.CommandText.Trim().StartsWith("select", StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCmd))
                        {
                            adapter.Fill(dt);
                        }
                        return dt;
                    }
                    else
                    {
                        int rows = sqlCmd.ExecuteNonQuery();
                        MessageBox.Show($"{rows} record(s) updated!");
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;
            if (disposing)
            {
                _conn?.Dispose();
            }
            _disposed = true;
        }
    }
}
