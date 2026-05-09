using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmParticipantsArchive : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmParticipantsArchive()
        {
            InitializeComponent();
        }

        private void frmParticipantsArchive_Load(object sender, EventArgs e)
        {
            LoadArchive();
            
            
        }
        

        // ==================== LOAD ARCHIVE DATA ====================
        private void LoadArchive()
        {
            string query = @"SELECT ArchiveID, ParticipantID, StudentID, FullName,
                   Course, YearLevel, Gender, ContactNumber, Email,
                   DateRegistered, DeletedDate, DeletedBy
                   FROM ParticipantsArchive 
                   ORDER BY DeletedDate DESC";

            DataTable dt = db.ExecuteQuery(query);
            dgvParticpantsArch.DataSource = dt;

            // Now format columns (after data is loaded)
            SetupGridColumns();
        }

        // ==================== SETUP GRID COLUMNS ====================
        private void SetupGridColumns()
        {
            dgvParticpantsArch.Columns["ArchiveID"].HeaderText = "Archive ID";
            dgvParticpantsArch.Columns["ArchiveID"].Width = 80;

           dgvParticpantsArch.Columns["ParticipantID"].HeaderText = "Part. ID";
           dgvParticpantsArch.Columns["ParticipantID"].Width = 60;

            dgvParticpantsArch.Columns["StudentID"].HeaderText = "Student ID";
            dgvParticpantsArch.Columns["StudentID"].Width = 90;

            dgvParticpantsArch.Columns["FullName"].HeaderText = "Full Name";
            dgvParticpantsArch.Columns["FullName"].Width = 150;

            dgvParticpantsArch.Columns["Course"].HeaderText = "Course";
            dgvParticpantsArch.Columns["Course"].Width = 70;

            dgvParticpantsArch.Columns["YearLevel"].HeaderText = "Year";
            dgvParticpantsArch.Columns["YearLevel"].Width = 70;

            dgvParticpantsArch.Columns["Gender"].HeaderText = "Gender";
            dgvParticpantsArch.Columns["Gender"].Width = 60;

            dgvParticpantsArch.Columns["ContactNumber"].HeaderText = "Contact";
            dgvParticpantsArch.Columns["ContactNumber"].Width = 100;

            dgvParticpantsArch.Columns["Email"].HeaderText = "Email";
            dgvParticpantsArch.Columns["Email"].Width = 150;

            dgvParticpantsArch.Columns["DateRegistered"].HeaderText = "Date Registered";
            dgvParticpantsArch.Columns["DateRegistered"].Width = 110;

            dgvParticpantsArch.Columns["DeletedDate"].HeaderText = "Archived Date";
            dgvParticpantsArch.Columns["DeletedDate"].Width = 110;

            dgvParticpantsArch.Columns["DeletedBy"].HeaderText = "Archived By";
            dgvParticpantsArch.Columns["DeletedBy"].Width = 100;
        }

        // ==================== SEARCH ARCHIVE ====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadArchive();
                return;
            }

            // ✅ FIXED: Search in ParticipantsArchive, not Participants
            string query = @"SELECT ArchiveID, ParticipantID, StudentID, FullName,
                   Course, YearLevel, Gender, ContactNumber, Email,
                   DateRegistered, DeletedDate, DeletedBy
                   FROM ParticipantsArchive
                   WHERE StudentID LIKE @Search 
                   OR FullName LIKE @Search 
                   OR Course LIKE @Search 
                   OR YearLevel LIKE @Search
                   ORDER BY DeletedDate DESC";

            SqlParameter[] parameters = {
        new SqlParameter("@Search", "%" + search + "%")
    };

            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvParticpantsArch.DataSource = dt;
        }

        // ==================== SEARCH ON ENTER KEY ====================
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void dgvParticpantsArch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvParticpantsArch.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a participant to restore!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int archiveID = Convert.ToInt32(dgvParticpantsArch.SelectedRows[0].Cells["ArchiveID"].Value);
            string fullName = dgvParticpantsArch.SelectedRows[0].Cells["FullName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Restore participant: {fullName}?", "Confirm Restore",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Get archived data
                string getQuery = "SELECT * FROM ParticipantsArchive WHERE ArchiveID = @ArchiveID";
                SqlParameter[] getParams = { new SqlParameter("@ArchiveID", archiveID) };
                DataTable dt = db.ExecuteQuery(getQuery, getParams);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int originalParticipantID = Convert.ToInt32(row["ParticipantID"]);

                    // Check if ParticipantID already exists
                    string checkIDQuery = "SELECT COUNT(*) FROM Participants WHERE ParticipantID = @ParticipantID";
                    SqlParameter[] checkIDParams = { new SqlParameter("@ParticipantID", originalParticipantID) };
                    int idExists = Convert.ToInt32(db.ExecuteQuery(checkIDQuery, checkIDParams).Rows[0][0]);

                    if (idExists > 0)
                    {
                        MessageBox.Show("This Participant ID already exists in the main table!", "Exists",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Use raw connection to keep IDENTITY_INSERT in same session
                    string connString = @"Server=(localdb)\MSSQLLocalDB;Database=SportfestDB;Integrated Security=True;";

                    using (SqlConnection conn = new SqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();

                            // Start transaction
                            SqlTransaction transaction = conn.BeginTransaction();

                            try
                            {
                                // Step 1: Enable IDENTITY_INSERT
                                SqlCommand cmd1 = new SqlCommand("SET IDENTITY_INSERT Participants ON", conn, transaction);
                                cmd1.ExecuteNonQuery();

                                // Step 2: Insert with original ID
                                string restoreQuery = @"INSERT INTO Participants 
                                              (ParticipantID, StudentID, FullName, Course, YearLevel, Gender, 
                                               ContactNumber, Email, DateRegistered)
                                              VALUES (@ParticipantID, @StudentID, @FullName, @Course, @YearLevel, 
                                                      @Gender, @Contact, @Email, @DateRegistered)";

                                SqlCommand cmd2 = new SqlCommand(restoreQuery, conn, transaction);
                                cmd2.Parameters.AddWithValue("@ParticipantID", originalParticipantID);
                                cmd2.Parameters.AddWithValue("@StudentID", row["StudentID"].ToString());
                                cmd2.Parameters.AddWithValue("@FullName", row["FullName"].ToString());
                                cmd2.Parameters.AddWithValue("@Course", row["Course"].ToString());
                                cmd2.Parameters.AddWithValue("@YearLevel", row["YearLevel"].ToString());
                                cmd2.Parameters.AddWithValue("@Gender", row["Gender"].ToString());
                                cmd2.Parameters.AddWithValue("@Contact", row["ContactNumber"].ToString());
                                cmd2.Parameters.AddWithValue("@Email", row["Email"].ToString());
                                cmd2.Parameters.AddWithValue("@DateRegistered", row["DateRegistered"]);
                                cmd2.ExecuteNonQuery();

                                // Step 3: Disable IDENTITY_INSERT
                                SqlCommand cmd3 = new SqlCommand("SET IDENTITY_INSERT Participants OFF", conn, transaction);
                                cmd3.ExecuteNonQuery();

                                // Step 4: Delete from archive
                                SqlCommand cmd4 = new SqlCommand("DELETE FROM ParticipantsArchive WHERE ArchiveID = @ArchiveID", conn, transaction);
                                cmd4.Parameters.AddWithValue("@ArchiveID", archiveID);
                                cmd4.ExecuteNonQuery();

                                // Commit all
                                transaction.Commit();

                                MessageBox.Show($"Participant restored successfully!\nParticipant ID: {originalParticipantID}",
                                    "Restored", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadArchive();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw ex;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error restoring: " + ex.Message, "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
    }
}