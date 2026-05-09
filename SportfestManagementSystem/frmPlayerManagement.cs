using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmPlayerManagement : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        
        private bool isAdding = false;
        private bool isEditing = false;

        public frmPlayerManagement()
        {
            InitializeComponent();
        }

        
        private void frmParticipants_Load(object sender, EventArgs e)
        {
            // Populate ComboBoxes
            cmbCourse.Items.AddRange(new string[] {
                "BSIT", "BSCS", "BSBA", "BSED", "BEED",
                "BSN", "BSCRIM", "BSCE", "BSEE", "BSME"
            });

            cmbYearLevel.Items.AddRange(new string[] {
                "1st Year", "2nd Year", "3rd Year", "4th Year"
            });

            LoadParticipants();
            DisableFields();
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
        }

        // ==================== LOAD DATA ====================
        private void LoadParticipants()
        {
            string query = @"SELECT ParticipantID, StudentID, FullName, Course,
                           YearLevel, Gender, ContactNumber, Email, DateRegistered
                           FROM Participants ORDER BY FullName";
            DataTable dt = db.ExecuteQuery(query);
            dgvParticipants.DataSource = dt;

            // Format columns
            dgvParticipants.Columns["ParticipantID"].HeaderText = "ID";
            dgvParticipants.Columns["ParticipantID"].Width = 50;
            dgvParticipants.Columns["StudentID"].HeaderText = "Student ID";
            dgvParticipants.Columns["FullName"].HeaderText = "Full Name";
            dgvParticipants.Columns["FullName"].Width = 150;
            dgvParticipants.Columns["ContactNumber"].HeaderText = "Contact";
            dgvParticipants.Columns["DateRegistered"].HeaderText = "Date Registered";
        }

        // ==================== FIELD CONTROLS ====================
        private void DisableFields()
        {
            txtParticipantID.Enabled = false;
            txtStudentID.Enabled = false;
            txtFullName.Enabled = false;
            cmbCourse.Enabled = false;
            cmbYearLevel.Enabled = false;
            rdoMale.Enabled = false;
            rdoFemale.Enabled = false;
            rdoOther.Enabled = false;
            txtContact.Enabled = false;
            txtEmail.Enabled = false;
        }

        private void EnableFields()
        {
            txtStudentID.Enabled = true;
            txtFullName.Enabled = true;
            cmbCourse.Enabled = true;
            cmbYearLevel.Enabled = true;
            rdoMale.Enabled = true;
            rdoFemale.Enabled = true;
            rdoOther.Enabled = true;
            txtContact.Enabled = true;
            txtEmail.Enabled = true;
        }

        private void ClearFields()
        {
            txtParticipantID.Clear();
            txtStudentID.Clear();
            txtFullName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbYearLevel.SelectedIndex = -1;
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            txtContact.Clear();
            txtEmail.Clear();
        }

        // ==================== ADD ====================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            isAdding = true;
            isEditing = false;
            ClearFields();
            EnableFields();
            txtStudentID.Focus();

            btnAdd.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        // ==================== SAVE ====================
        private void btnSave_Click(object sender, EventArgs e)
        {
            // VALIDATION: No empty fields
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                cmbCourse.SelectedIndex == -1 ||
                cmbYearLevel.SelectedIndex == -1 ||
                (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked))
            {
                MessageBox.Show("Please fill in all required fields (marked with *)!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // VALIDATION: Email format
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Please enter a valid email address!",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
            }

            string gender = rdoMale.Checked ? "Male" : (rdoFemale.Checked ? "Female" : "Other");

            string query = @"INSERT INTO Participants (StudentID, FullName, Course, YearLevel,
                           Gender, ContactNumber, Email)
                           VALUES (@StudentID, @FullName, @Course, @YearLevel,
                           @Gender, @Contact, @Email)";

            SqlParameter[] parameters = {
                new SqlParameter("@StudentID", txtStudentID.Text.Trim()),
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Course", cmbCourse.SelectedItem.ToString()),
                new SqlParameter("@YearLevel", cmbYearLevel.SelectedItem.ToString()),
                new SqlParameter("@Gender", gender),
                new SqlParameter("@Contact", txtContact.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim())
            };

            int result = db.ExecuteNonQuery(query, parameters);

            if (result > 0)
            {
                MessageBox.Show("Participant saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                DisableFields();

                btnSave.Enabled = false;
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;

                LoadParticipants();
            }
        }

        // ==================== EDIT ====================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtParticipantID.Text))
            {
                MessageBox.Show("Please select a record from the table first!",
                    "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isEditing = true;
            isAdding = false;
            EnableFields();
            txtStudentID.Focus();

            btnAdd.Enabled = false;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = false;
        }

        // ==================== UPDATE ====================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                cmbCourse.SelectedIndex == -1 ||
                cmbYearLevel.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gender = rdoMale.Checked ? "Male" : (rdoFemale.Checked ? "Female" : "Other");

            string query = @"UPDATE Participants SET
                           StudentID = @StudentID,
                           FullName = @FullName,
                           Course = @Course,
                           YearLevel = @YearLevel,
                           Gender = @Gender,
                           ContactNumber = @Contact,
                           Email = @Email
                           WHERE ParticipantID = @ParticipantID";

            SqlParameter[] parameters = {
                new SqlParameter("@StudentID", txtStudentID.Text.Trim()),
                new SqlParameter("@FullName", txtFullName.Text.Trim()),
                new SqlParameter("@Course", cmbCourse.SelectedItem.ToString()),
                new SqlParameter("@YearLevel", cmbYearLevel.SelectedItem.ToString()),
                new SqlParameter("@Gender", gender),
                new SqlParameter("@Contact", txtContact.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@ParticipantID", Convert.ToInt32(txtParticipantID.Text))
            };

            int result = db.ExecuteNonQuery(query, parameters);

            if (result > 0)
            {
                MessageBox.Show("Participant updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                DisableFields();
                btnUpdate.Enabled = false;
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;

                LoadParticipants();
            }
        }
        

        // ==================== DELETE ====================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtParticipantID.Text))
            {
                MessageBox.Show("Please select a record to archive!",
                    "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int participantID = Convert.ToInt32(txtParticipantID.Text);
            string fullName = txtFullName.Text;

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to archive this participant?\n\n" +
                $"Name: {fullName}\n" +
                $"Student ID: {txtStudentID.Text}\n\n" +
                "This will move the record and all linked data to the archive.",
                "Confirm Archive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                // Step 1: Check if participant has EventResults
                string checkResultsQuery = "SELECT COUNT(*) FROM [EventResults] WHERE ParticipantID = @ParticipantID";
                SqlParameter[] checkParams = { new SqlParameter("@ParticipantID", participantID) };
                int resultCount = Convert.ToInt32(db.ExecuteQuery(checkResultsQuery, checkParams).Rows[0][0]);

                // Step 2: Archive EventResults first (if any)
                if (resultCount > 0)
                {
                    // Get all results for this participant
                    string getResultsQuery = @"SELECT r.*, e.EventName 
                                     FROM [EventResults] r
                                     JOIN [SportsEvents] e ON r.EventID = e.EventID
                                     WHERE r.ParticipantID = @ParticipantID";
                    SqlParameter[] getResultsParams = { new SqlParameter("@ParticipantID", participantID) };
                    DataTable resultsDt = db.ExecuteQuery(getResultsQuery, getResultsParams);

                    // Archive each result
                    foreach (DataRow resultRow in resultsDt.Rows)
                    {
                        string archiveResultQuery = @"INSERT INTO EventResultsArchive 
                                            (ResultID, EventID, ParticipantID, EventName, StudentID, FullName,
                                             Course, YearLevel, Score, Ranking, Remarks, RecordedDate, DeletedBy)
                                            VALUES (@ResultID, @EventID, @ParticipantID, @EventName, @StudentID,
                                                    @FullName, @Course, @YearLevel, @Score, @Ranking, @Remarks, @RecordedDate, @DeletedBy)";

                        SqlParameter[] archiveResultParams = {
                    new SqlParameter("@ResultID", resultRow["ResultID"]),
                    new SqlParameter("@EventID", resultRow["EventID"]),
                    new SqlParameter("@ParticipantID", participantID),
                    new SqlParameter("@EventName", resultRow["EventName"].ToString()),
                    new SqlParameter("@StudentID", txtStudentID.Text),
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Course", cmbCourse.SelectedItem?.ToString() ?? ""),
                    new SqlParameter("@YearLevel", cmbYearLevel.SelectedItem?.ToString() ?? ""),
                    new SqlParameter("@Score", resultRow["Score"].ToString()),
                    new SqlParameter("@Ranking", resultRow["Ranking"]),
                    new SqlParameter("@Remarks", resultRow["Remarks"].ToString()),
                    new SqlParameter("@RecordedDate", resultRow["RecordedDate"]),
                    new SqlParameter("@DeletedBy", "Admin")
                };

                        db.ExecuteNonQuery(archiveResultQuery, archiveResultParams);
                    }

                    // Delete from EventResults
                    string deleteResultsQuery = "DELETE FROM [EventResults] WHERE ParticipantID = @ParticipantID";
                    SqlParameter[] deleteResultsParams = { new SqlParameter("@ParticipantID", participantID) };
                    db.ExecuteNonQuery(deleteResultsQuery, deleteResultsParams);
                }

                // Step 3: Check if participant has EventRegistrations
                string checkRegQuery = "SELECT COUNT(*) FROM [EventParticipants] WHERE ParticipantID = @ParticipantID";
                SqlParameter[] checkRegParams = { new SqlParameter("@ParticipantID", participantID) };
                int regCount = Convert.ToInt32(db.ExecuteQuery(checkRegQuery, checkRegParams).Rows[0][0]);

                if (regCount > 0)
                {
                    // Delete registrations (or archive them too if needed)
                    string deleteRegQuery = "DELETE FROM [EventParticipants] WHERE ParticipantID = @ParticipantID";
                    SqlParameter[] deleteRegParams = { new SqlParameter("@ParticipantID", participantID) };
                    db.ExecuteNonQuery(deleteRegQuery, deleteRegParams);
                }

                // Step 4: Get participant data
                string getQuery = "SELECT * FROM Participants WHERE ParticipantID = @ParticipantID";
                SqlParameter[] getParams = { new SqlParameter("@ParticipantID", participantID) };
                DataTable dt = db.ExecuteQuery(getQuery, getParams);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Step 5: Insert into ParticipantsArchive
                    string archiveQuery = @"INSERT INTO ParticipantsArchive 
                                  (ParticipantID, StudentID, FullName, Course, YearLevel,
                                   Gender, ContactNumber, Email, DateRegistered, DeletedBy)
                                  VALUES (@ParticipantID, @StudentID, @FullName, @Course, @YearLevel,
                                          @Gender, @Contact, @Email, @DateRegistered, @DeletedBy)";

                    SqlParameter[] archiveParams = {
                new SqlParameter("@ParticipantID", participantID),
                new SqlParameter("@StudentID", row["StudentID"].ToString()),
                new SqlParameter("@FullName", row["FullName"].ToString()),
                new SqlParameter("@Course", row["Course"].ToString()),
                new SqlParameter("@YearLevel", row["YearLevel"].ToString()),
                new SqlParameter("@Gender", row["Gender"].ToString()),
                new SqlParameter("@Contact", row["ContactNumber"].ToString()),
                new SqlParameter("@Email", row["Email"].ToString()),
                new SqlParameter("@DateRegistered", row["DateRegistered"]),
                new SqlParameter("@DeletedBy", "Admin")
            };

                    if (db.ExecuteNonQuery(archiveQuery, archiveParams) > 0)
                    {
                        // Step 6: Delete from main table
                        string deleteQuery = "DELETE FROM Participants WHERE ParticipantID = @ParticipantID";
                        SqlParameter[] deleteParams = { new SqlParameter("@ParticipantID", participantID) };

                        if (db.ExecuteNonQuery(deleteQuery, deleteParams) > 0)
                        {
                            string msg = "Participant archived successfully!";
                            if (resultCount > 0) msg += $"\n{resultCount} result(s) also archived.";
                            if (regCount > 0) msg += $"\n{regCount} registration(s) removed.";

                            MessageBox.Show(msg, "Archived",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadParticipants();
                        }
                    }
                }
            }
        }

        // ==================== CLEAR ====================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            DisableFields();
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
            btnAdd.Enabled = true;
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }

        // ==================== SEARCH ====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadParticipants();
                return;
            }

            string query = @"SELECT * FROM Participants
                           WHERE StudentID LIKE @Search OR
                           FullName LIKE @Search OR
                           Course LIKE @Search OR
                           YearLevel LIKE @Search
                           ORDER BY FullName";

            SqlParameter[] parameters = {
                new SqlParameter("@Search", "%" + search + "%")
            };

            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvParticipants.DataSource = dt;
        }

        // ==================== GRID CLICK ====================
        private void dgvParticipants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        // ==================== LABEL CLICK (EMPTY) ====================
        private void label1_Click(object sender, EventArgs e)
        {
            // Empty - can delete if not needed
        }

        private void dgvParticipants_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvParticipants.Rows[e.RowIndex];

                txtParticipantID.Text = row.Cells["ParticipantID"].Value.ToString();
                txtStudentID.Text = row.Cells["StudentID"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                cmbCourse.SelectedItem = row.Cells["Course"].Value.ToString();
                cmbYearLevel.SelectedItem = row.Cells["YearLevel"].Value.ToString();

                string gender = row.Cells["Gender"].Value.ToString();
                if (gender == "Male") rdoMale.Checked = true;
                else if (gender == "Female") rdoFemale.Checked = true;
                else rdoOther.Checked = true;

                txtContact.Text = row.Cells["ContactNumber"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            }
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            frmParticipantsArchive participantsarchForm = new frmParticipantsArchive();
            participantsarchForm.ShowDialog();
        }
    }
}   