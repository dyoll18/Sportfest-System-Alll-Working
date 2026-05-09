using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmGameArchive : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmGameArchive()
        {
            InitializeComponent();
        }
        private void LoadEvents()
        {
            string query = "SELECT EventID, EventName FROM [SportsEvents] WHERE Status != 'Completed'";
            DataTable dt = db.ExecuteQuery(query);
            
        }
        private void frmGameArchive_Load(object sender, EventArgs e)
        {
            LoadEvents();
            LoadParticipants();
            LoadRegistrations();
            LoadArchive();
            
            
        }
        private void LoadParticipants()
        {
            string query = "SELECT ParticipantID, StudentID + ' - ' + FullName AS DisplayName FROM Participants";
            DataTable dt = db.ExecuteQuery(query);
            
        }

        private void LoadArchive()
        {
            string query = @"SELECT ArchiveID, EPID, EventName, StudentID, FullName,
                           TeamName, Position, RegistrationDate, DeletedDate
                           FROM EventParticipantsArchive 
                           ORDER BY DeletedDate DESC";
            dgvArchive.DataSource = db.ExecuteQuery(query);
        }
        private void LoadRegistrations()
        {
            string query = @"SELECT ep.EPID, e.EventName, p.StudentID, p.FullName,
                           ep.TeamName, ep.Position, ep.RegistrationDate
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           ORDER BY ep.RegistrationDate DESC";
            dgvArchive.DataSource = db.ExecuteQuery(query);
        }

        // ==================== RESTORE REGISTRATION (WITH ORIGINAL EPID) ====================
        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvArchive.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a registration to restore!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int archiveID = Convert.ToInt32(dgvArchive.SelectedRows[0].Cells["ArchiveID"].Value);
            string fullName = dgvArchive.SelectedRows[0].Cells["FullName"].Value.ToString();
            int originalEPID = Convert.ToInt32(dgvArchive.SelectedRows[0].Cells["EPID"].Value);

            DialogResult confirm = MessageBox.Show($"Restore registration for: {fullName}?\n\nOriginal EPID: {originalEPID}",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Get archived data
                string getQuery = "SELECT * FROM EventParticipantsArchive WHERE ArchiveID = @ArchiveID";
                SqlParameter[] getParams = { new SqlParameter("@ArchiveID", archiveID) };
                DataTable dt = db.ExecuteQuery(getQuery, getParams);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int eventID = Convert.ToInt32(row["EventID"]);
                    int participantID = Convert.ToInt32(row["ParticipantID"]);

                    // Check if event exists
                    string checkEventQuery = "SELECT COUNT(*) FROM [SportsEvents] WHERE EventID = @EventID";
                    SqlParameter[] checkEventParams = { new SqlParameter("@EventID", eventID) };
                    int eventExists = Convert.ToInt32(db.ExecuteQuery(checkEventQuery, checkEventParams).Rows[0][0]);

                    if (eventExists == 0)
                    {
                        MessageBox.Show("Cannot restore! The original event has been deleted.\n" +
                            "Please restore the event first from Event Archive.",
                            "Event Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Check if EPID already exists
                    string checkEPIDQuery = "SELECT COUNT(*) FROM [EventParticipants] WHERE EPID = @EPID";
                    SqlParameter[] checkEPIDParams = { new SqlParameter("@EPID", originalEPID) };
                    int epidExists = Convert.ToInt32(db.ExecuteQuery(checkEPIDQuery, checkEPIDParams).Rows[0][0]);

                    if (epidExists > 0)
                    {
                        MessageBox.Show($"EPID {originalEPID} already exists in the main table!", "Exists",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Check if registration exists (same event+participant)
                    string checkRegQuery = @"SELECT COUNT(*) FROM [EventParticipants] 
                                           WHERE EventID = @EventID AND ParticipantID = @ParticipantID";
                    SqlParameter[] checkRegParams = {
                        new SqlParameter("@EventID", eventID),
                        new SqlParameter("@ParticipantID", participantID)
                    };
                    int regExists = Convert.ToInt32(db.ExecuteQuery(checkRegQuery, checkRegParams).Rows[0][0]);

                    if (regExists > 0)
                    {
                        DialogResult justRemove = MessageBox.Show(
                            "This registration already exists in the main table!\n\nRemove from archive only?",
                            "Already Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (justRemove == DialogResult.Yes)
                        {
                            string delQuery = "DELETE FROM EventParticipantsArchive WHERE ArchiveID = @ArchiveID";
                            SqlParameter[] delParams = { new SqlParameter("@ArchiveID", archiveID) };
                            db.ExecuteNonQuery(delQuery, delParams);
                            LoadArchive();
                        }
                        return;
                    }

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
                                // Enable IDENTITY_INSERT for EventParticipants
                                SqlCommand cmd1 = new SqlCommand("SET IDENTITY_INSERT [EventParticipants] ON", conn, transaction);
                                cmd1.ExecuteNonQuery();

                                // Insert with ORIGINAL EPID
                                string restoreQuery = @"INSERT INTO [EventParticipants] 
                                                      (EPID, EventID, ParticipantID, TeamName, Position, RegistrationDate)
                                                      VALUES (@EPID, @EventID, @ParticipantID, @Team, @Position, @RegDate)";

                                SqlCommand cmd2 = new SqlCommand(restoreQuery, conn, transaction);
                                cmd2.Parameters.AddWithValue("@EPID", originalEPID);
                                cmd2.Parameters.AddWithValue("@EventID", eventID);
                                cmd2.Parameters.AddWithValue("@ParticipantID", participantID);
                                cmd2.Parameters.AddWithValue("@Team", row["TeamName"]?.ToString() ?? "");
                                cmd2.Parameters.AddWithValue("@Position", row["Position"]?.ToString() ?? "");
                                cmd2.Parameters.AddWithValue("@RegDate", row["RegistrationDate"]);
                                cmd2.ExecuteNonQuery();

                                // Disable IDENTITY_INSERT
                                SqlCommand cmd3 = new SqlCommand("SET IDENTITY_INSERT [EventParticipants] OFF", conn, transaction);
                                cmd3.ExecuteNonQuery();

                                // Delete from archive
                                SqlCommand cmd4 = new SqlCommand("DELETE FROM EventParticipantsArchive WHERE ArchiveID = @ArchiveID", conn, transaction);
                                cmd4.Parameters.AddWithValue("@ArchiveID", archiveID);
                                cmd4.ExecuteNonQuery();

                                transaction.Commit();

                                MessageBox.Show($"Registration restored successfully!\n\nOriginal EPID: {originalEPID}",
                                    "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadArchive();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Restore failed: " + ex.Message, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection error: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadArchive();
                return;
            }

            string query = @"SELECT ArchiveID, EPID, EventName, StudentID, FullName,
                           TeamName, Position, RegistrationDate, DeletedDate
                           FROM EventParticipantsArchive 
                           ORDER BY DeletedDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@Search", "%" + search + "%")
            };

            dgvArchive.DataSource = db.ExecuteQuery(query, parameters);
        }

        private void dgvArchive_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            

            if (string.IsNullOrEmpty(search))
            {
                LoadArchive(); // Load all archive records
                return;
            }

            // ✅ FIXED: Added WHERE clause to filter archive
            string query = @"SELECT ArchiveID, EPID, EventName, StudentID, FullName,
                   TeamName, Position, RegistrationDate, DeletedDate
                   FROM EventParticipantsArchive 
                   WHERE EventName LIKE @Search
                   OR StudentID LIKE @Search
                   OR FullName LIKE @Search
                   OR TeamName LIKE @Search
                   OR Position LIKE @Search
                   ORDER BY DeletedDate DESC";

            SqlParameter[] parameters = {
        new SqlParameter("@Search", "%" + search + "%")
    };

            dgvArchive.DataSource = db.ExecuteQuery(query, parameters);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}