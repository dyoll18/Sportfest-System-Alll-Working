using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public class DatabaseConnection
    {
        // LOCALDB CONNECTION STRING - Works offline!
        private string connectionString = @"Server=(localdb)\MSSQLLocalDB;
                                            Database=SportfestDB;
                                            Integrated Security=True;";

        private SqlConnection conn;

        public DatabaseConnection()
        {
            conn = new SqlConnection(connectionString);
        }

        public SqlConnection GetConnection() => conn;

        public void OpenConnection()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Cannot connect to LocalDB!\n\n" +
                    "Error: " + ex.Message + "\n\n" +
                    "Please make sure:\n" +
                    "1. SQL Server Express LocalDB is installed\n" +
                    "2. Run: sqllocaldb start MSSQLLocalDB\n" +
                    "3. Database 'SportfestDB' is created",
                    "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public void CloseConnection()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        // For SELECT queries - returns DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Query Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }

        // For INSERT, UPDATE, DELETE - returns rows affected
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                OpenConnection();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Execution Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CloseConnection();
            }
            return rowsAffected;
        }
    }
}