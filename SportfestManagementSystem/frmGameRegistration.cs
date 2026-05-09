using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmGameRegistration : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private bool isEditing = false;

        public frmGameRegistration()
        {
            InitializeComponent();
        }

        private void frmGameRegistration_Load(object sender, EventArgs e)
        {
            
        }

        // ==================== LOAD EVENTS ====================
        private void LoadEvents()
        {
            string query = "SELECT EventID, EventName FROM [SportsEvents] WHERE Status != 'Completed'";
            DataTable dt = db.ExecuteQuery(query);
            cmbEvents.DataSource = dt;
            cmbEvents.DisplayMember = "EventName";
            cmbEvents.ValueMember = "EventID";
        }

        // ==================== LOAD PARTICIPANTS ====================
        private void LoadParticipants()
        {
            string query = "SELECT ParticipantID, StudentID + ' - ' + FullName AS DisplayName FROM Participants";
            DataTable dt = db.ExecuteQuery(query);
            cmbParticipants.DataSource = dt;
            cmbParticipants.DisplayMember = "DisplayName";
            cmbParticipants.ValueMember = "ParticipantID";
        }

        // ==================== LOAD REGISTRATIONS ====================
        private void LoadRegistrations()
        {
            string query = @"SELECT ep.EPID, e.EventName, p.StudentID, p.FullName,
                           ep.TeamName, ep.Position, ep.RegistrationDate
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           ORDER BY ep.RegistrationDate DESC";
            dgvRegistrations.DataSource = db.ExecuteQuery(query);
        }

        
        private void btnRegister_Click(object sender, EventArgs e)
        {
            
        }

        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            
        }

        
        private void btnRemove_Click(object sender, EventArgs e)
        {
            
        }

        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            
        }

        
        private void btnClear_Click(object sender, EventArgs e)
        {
            
        }

        private void ClearFields()
        {
            txtEPID.Clear();
            if (cmbEvents.Items.Count > 0) cmbEvents.SelectedIndex = 0;
            if (cmbParticipants.Items.Count > 0) cmbParticipants.SelectedIndex = 0;
            txtTeamName.Clear();
            if (cmbPosition.Items.Count > 0) cmbPosition.SelectedIndex = 0;

            btnRegister.Enabled = true;
            btnUpdate.Enabled = false;
            isEditing = false;
        }

        
        private void btnArchive_Click(object sender, EventArgs e)
        {
            
        }

       
        private void dgvRegistrations_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        // ==================== SOFT DELETE (ARCHIVE) ====================
        private void btnRemove_Click_1(object sender, EventArgs e)
        {
            if (dgvRegistrations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a registration to archive!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow row = dgvRegistrations.SelectedRows[0];
            int epID = Convert.ToInt32(row.Cells["EPID"].Value);
            string fullName = row.Cells["FullName"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to archive this registration?\n\n" +
                $"Participant: {fullName}\n\n" +
                "This will move the registration to archive instead of permanently deleting it.",
                "Confirm Archive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Step 1: Get full registration data
                string getQuery = @"SELECT ep.*, e.EventName, p.StudentID, p.FullName
                                  FROM [EventParticipants] ep
                                  JOIN [SportsEvents] e ON ep.EventID = e.EventID
                                  JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                                  WHERE ep.EPID = @EPID";

                SqlParameter[] getParams = { new SqlParameter("@EPID", epID) };
                DataTable dt = db.ExecuteQuery(getQuery, getParams);

                if (dt.Rows.Count > 0)
                {
                    DataRow dataRow = dt.Rows[0];

                    // Step 2: Insert into archive
                    string archiveQuery = @"INSERT INTO EventParticipantsArchive 
                                          (EPID, EventID, ParticipantID, EventName, StudentID, FullName,
                                           TeamName, Position, RegistrationDate, DeletedBy)
                                          VALUES (@EPID, @EventID, @ParticipantID, @EventName, @StudentID,
                                                  @FullName, @Team, @Position, @RegDate, @DeletedBy)";

                    SqlParameter[] archiveParams = {
                        new SqlParameter("@EPID", epID),
                        new SqlParameter("@EventID", dataRow["EventID"]),
                        new SqlParameter("@ParticipantID", dataRow["ParticipantID"]),
                        new SqlParameter("@EventName", dataRow["EventName"].ToString()),
                        new SqlParameter("@StudentID", dataRow["StudentID"].ToString()),
                        new SqlParameter("@FullName", dataRow["FullName"].ToString()),
                        new SqlParameter("@Team", dataRow["TeamName"].ToString()),
                        new SqlParameter("@Position", dataRow["Position"].ToString()),
                        new SqlParameter("@RegDate", dataRow["RegistrationDate"]),
                        new SqlParameter("@DeletedBy", "Admin")
                    };

                    if (db.ExecuteNonQuery(archiveQuery, archiveParams) > 0)
                    {
                        // Step 3: Delete from original table
                        string deleteQuery = "DELETE FROM [EventParticipants] WHERE EPID = @EPID";
                        SqlParameter[] deleteParams = { new SqlParameter("@EPID", epID) };

                        if (db.ExecuteNonQuery(deleteQuery, deleteParams) > 0)
                        {
                            MessageBox.Show("Registration archived successfully!", "Archived",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadRegistrations();
                        }
                    }
                }
            }
        }

        private void frmGameRegistration_Load_1(object sender, EventArgs e)
        {
            LoadEvents();
            LoadParticipants();
            LoadRegistrations();

            cmbPosition.Items.AddRange(new string[] {
                "Player", "Captain", "Substitute", "Coach"
            });

            // Disable update button initially
            btnUpdate.Enabled = false;
        }

        // ==================== SEARCH ====================
        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadRegistrations();
                return;
            }

            string query = @"SELECT ep.EPID, e.EventName, p.StudentID, p.FullName,
                           ep.TeamName, ep.Position, ep.RegistrationDate
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           WHERE e.EventName LIKE @Search
                           OR p.StudentID LIKE @Search
                           OR p.FullName LIKE @Search
                           OR ep.TeamName LIKE @Search
                           OR ep.Position LIKE @Search
                           ORDER BY ep.RegistrationDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@Search", "%" + search + "%")
            };

            dgvRegistrations.DataSource = db.ExecuteQuery(query, parameters);
        }

        // ==================== OPEN ARCHIVE ====================
        private void btnArchive_Click_1(object sender, EventArgs e)
        {
            frmGameArchive archiveForm = new frmGameArchive();
            archiveForm.ShowDialog();
            LoadRegistrations(); // Refresh after closing archive
        }

        // ==================== GRID CLICK (SELECT ROW) ====================
        private void dgvRegistrations_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Just select the row, user must click Edit to load into fields
                dgvRegistrations.Rows[e.RowIndex].Selected = true;
            }
        }

        // ==================== CLEAR FIELDS ====================
        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ==================== UPDATE ====================
        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEPID.Text))
            {
                MessageBox.Show("No registration selected for update!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEvents.SelectedIndex == -1 || cmbParticipants.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both Event and Participant!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE [EventParticipants] SET
                           EventID = @EventID,
                           ParticipantID = @ParticipantID,
                           TeamName = @Team,
                           Position = @Position
                           WHERE EPID = @EPID";

            SqlParameter[] parameters = {
                new SqlParameter("@EventID", cmbEvents.SelectedValue),
                new SqlParameter("@ParticipantID", cmbParticipants.SelectedValue),
                new SqlParameter("@Team", txtTeamName.Text.Trim()),
                new SqlParameter("@Position", cmbPosition.SelectedItem?.ToString() ?? "Player"),
                new SqlParameter("@EPID", Convert.ToInt32(txtEPID.Text))
            };

            if (db.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Registration updated successfully!", "Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                btnRegister.Enabled = true;
                btnUpdate.Enabled = false;
                LoadRegistrations();
            }
        }

        // ==================== EDIT (LOAD SELECTED TO FIELDS) ====================
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (dgvRegistrations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a registration to edit!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isEditing = true;

            // Load selected row data into fields
            DataGridViewRow row = dgvRegistrations.SelectedRows[0];
            int epID = Convert.ToInt32(row.Cells["EPID"].Value);

            // Get full data from database
            string query = @"SELECT ep.*, e.EventName, p.StudentID + ' - ' + p.FullName AS DisplayName
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           WHERE ep.EPID = @EPID";

            SqlParameter[] parameters = { new SqlParameter("@EPID", epID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow dataRow = dt.Rows[0];

                // Set EPID for updating
                txtEPID.Text = dataRow["EPID"].ToString();

                // Select event in combo
                string eventName = dataRow["EventName"].ToString();
                for (int i = 0; i < cmbEvents.Items.Count; i++)
                {
                    DataRowView drv = cmbEvents.Items[i] as DataRowView;
                    if (drv["EventName"].ToString() == eventName)
                    {
                        cmbEvents.SelectedIndex = i;
                        break;
                    }
                }

                // Select participant in combo
                string displayName = dataRow["DisplayName"].ToString();
                for (int i = 0; i < cmbParticipants.Items.Count; i++)
                {
                    DataRowView drv = cmbParticipants.Items[i] as DataRowView;
                    if (drv["DisplayName"].ToString() == displayName)
                    {
                        cmbParticipants.SelectedIndex = i;
                        break;
                    }
                }

                txtTeamName.Text = dataRow["TeamName"].ToString();
                cmbPosition.SelectedItem = dataRow["Position"].ToString();

                // Enable update button, disable register
                btnRegister.Enabled = false;
                btnUpdate.Enabled = true;
            }
        }

        // ==================== REGISTER (ADD NEW) ====================
        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            if (cmbEvents.SelectedIndex == -1 || cmbParticipants.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both Event and Participant!",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO [EventParticipants] (EventID, ParticipantID, TeamName, Position)
                           VALUES (@EventID, @ParticipantID, @Team, @Position)";

            SqlParameter[] parameters = {
                new SqlParameter("@EventID", cmbEvents.SelectedValue),
                new SqlParameter("@ParticipantID", cmbParticipants.SelectedValue),
                new SqlParameter("@Team", txtTeamName.Text.Trim()),
                new SqlParameter("@Position", cmbPosition.SelectedItem?.ToString() ?? "Player")
            };

            try
            {
                if (db.ExecuteNonQuery(query, parameters) > 0)
                {
                    MessageBox.Show("Registration successful!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadRegistrations();
                }
            }
            catch
            {
                MessageBox.Show("This participant is already registered in this event!",
                    "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtEPID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}