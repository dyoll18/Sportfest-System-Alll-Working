using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmGManageArchive : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmGManageArchive()
        {
            InitializeComponent();
        }

        private void frmArchive_Load(object sender, EventArgs e)
        {
            LoadEvents();
            LoadArchive();
        }
        private void LoadEvents()
        {
            string query = "SELECT * FROM [SportsEvents] ORDER BY EventDate";
            DataTable dt = db.ExecuteQuery(query);
            dgvEvents.DataSource = dt;
        }

        private void LoadArchive()
        {
            string query = @"SELECT ArchiveID, EventID, EventName, EventCategory, 
                           EventDate, Venue, Status, DeletedDate
                           FROM SportsEventsArchive 
                           ORDER BY DeletedDate DESC";
            dgvEvents.DataSource = db.ExecuteQuery(query);
        }

        // ==================== RESTORE EVENT WITH ORIGINAL EventID ====================
        private void btnRestore_Click_1(object sender, EventArgs e)
        {
            if (dgvEvents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an event to restore!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int archiveID = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["ArchiveID"].Value);
            string eventName = dgvEvents.SelectedRows[0].Cells["EventName"].Value.ToString();
            int originalEventID = Convert.ToInt32(dgvEvents.SelectedRows[0].Cells["EventID"].Value);

            DialogResult confirm = MessageBox.Show(
                $"Restore event: {eventName}?\n\nOriginal Event ID: {originalEventID}",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Check if EventID already exists in main table
                string checkQuery = "SELECT COUNT(*) FROM [SportsEvents] WHERE EventID = @EventID";
                SqlParameter[] checkParams = { new SqlParameter("@EventID", originalEventID) };
                int exists = Convert.ToInt32(db.ExecuteQuery(checkQuery, checkParams).Rows[0][0]);

                if (exists > 0)
                {
                    DialogResult justRemove = MessageBox.Show(
                        $"Event ID {originalEventID} already exists in the main table!\n\n" +
                        "Remove from archive only?",
                        "Already Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (justRemove == DialogResult.Yes)
                    {
                        string delQuery = "DELETE FROM SportsEventsArchive WHERE ArchiveID = @ArchiveID";
                        SqlParameter[] delParams = { new SqlParameter("@ArchiveID", archiveID) };
                        db.ExecuteNonQuery(delQuery, delParams);
                        LoadArchive();
                    }
                    return;
                }

                // Get archived data
                string getQuery = "SELECT * FROM SportsEventsArchive WHERE ArchiveID = @ArchiveID";
                SqlParameter[] getParams = { new SqlParameter("@ArchiveID", archiveID) };
                DataTable dt = db.ExecuteQuery(getQuery, getParams);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Archive record not found!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DataRow row = dt.Rows[0];

                // ====== RAW CONNECTION FOR IDENTITY_INSERT ======
                string connString = @"Server=(localdb)\MSSQLLocalDB;Database=SportfestDB;Integrated Security=True;";

                using (SqlConnection conn = new SqlConnection(connString))
                {
                    try
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();

                        try
                        {
                            // Enable IDENTITY_INSERT for SportsEvents
                            SqlCommand cmd1 = new SqlCommand("SET IDENTITY_INSERT [SportsEvents] ON", conn, transaction);
                            cmd1.ExecuteNonQuery();

                            // Insert with ORIGINAL EventID
                            string restoreQuery = @"INSERT INTO [SportsEvents] 
                                                  (EventID, EventName, EventCategory, EventDate, 
                                                   Venue, Description, Status)
                                                  VALUES (@EventID, @EventName, @Category, @Date, 
                                                          @Venue, @Desc, @Status)";

                            SqlCommand cmd2 = new SqlCommand(restoreQuery, conn, transaction);
                            cmd2.Parameters.AddWithValue("@EventID", originalEventID);
                            cmd2.Parameters.AddWithValue("@EventName", row["EventName"].ToString());
                            cmd2.Parameters.AddWithValue("@Category", row["EventCategory"].ToString());
                            cmd2.Parameters.AddWithValue("@Date", Convert.ToDateTime(row["EventDate"]));
                            cmd2.Parameters.AddWithValue("@Venue", row["Venue"]?.ToString() ?? "");
                            cmd2.Parameters.AddWithValue("@Desc", row["Description"]?.ToString() ?? "");
                            cmd2.Parameters.AddWithValue("@Status", row["Status"].ToString());

                            int rowsAffected = cmd2.ExecuteNonQuery();

                            // Disable IDENTITY_INSERT
                            SqlCommand cmd3 = new SqlCommand("SET IDENTITY_INSERT [SportsEvents] OFF", conn, transaction);
                            cmd3.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                // Delete from archive
                                SqlCommand cmd4 = new SqlCommand("DELETE FROM SportsEventsArchive WHERE ArchiveID = @ArchiveID", conn, transaction);
                                cmd4.Parameters.AddWithValue("@ArchiveID", archiveID);
                                cmd4.ExecuteNonQuery();

                                transaction.Commit();

                                MessageBox.Show(
                                    $"Event restored successfully!\n\n" +
                                    $"Event: {eventName}\n" +
                                    $"Event ID: {originalEventID}",
                                    "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                LoadArchive();
                            }
                            else
                            {
                                transaction.Rollback();
                                MessageBox.Show("Failed to restore event!", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show(
                                $"Restore failed!\n\n" +
                                $"Error: {ex.Message}\n\n" +
                                $"This might happen if:\n" +
                                "- The EventID already exists\n" +
                                "- Required columns are missing\n" +
                                "- Database permissions issue",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Connection error: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadArchive(); // Load all archive records
                return;
            }

            // ✅ FIXED: Search in SportsEventsArchive, not SportsEvents
            string query = @"SELECT ArchiveID, EventID, EventName, EventCategory, 
                   EventDate, Venue, Status, DeletedDate
                   FROM SportsEventsArchive 
                   WHERE EventName LIKE @Search 
                   OR EventCategory LIKE @Search
                   OR Venue LIKE @Search
                   OR Status LIKE @Search
                   ORDER BY DeletedDate DESC";

            SqlParameter[] parameters = {
        new SqlParameter("@Search", "%" + search + "%")
    };

            dgvEvents.DataSource = db.ExecuteQuery(query, parameters);
        }
    }
}