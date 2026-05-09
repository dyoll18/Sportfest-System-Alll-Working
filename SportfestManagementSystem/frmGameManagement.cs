using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    
    public partial class frmGameManagement : Form
    {

        DatabaseConnection db = new DatabaseConnection();
        private bool isAdding = false;
        private bool isEditing = false;

        public frmGameManagement()
        {
            InitializeComponent();
        }

        private void frmEvents_Load(object sender, EventArgs e)
        {
            // Populate ComboBoxes
            cmbCategory.Items.AddRange(new string[] {
                "Basketball", "Volleyball", "Badminton", "Track and Field",
                "Swimming", "Chess", "Table Tennis", "Football", "Esports"
            });

            cmbStatus.Items.AddRange(new string[] {
                "Upcoming", "Ongoing", "Completed", "Cancelled"
            });

            LoadEvents();
            DisableFields();
            btnSave.Enabled = false;
            btnUpdate.Enabled = false;
        }

        // ==================== LOAD DATA ====================
        private void LoadEvents()
        {
            string query = "SELECT * FROM [SportsEvents] ORDER BY EventDate";
            DataTable dt = db.ExecuteQuery(query);
            dgvEvents.DataSource = dt;
        }

        // ==================== FIELD CONTROLS ====================
        private void DisableFields()
        {
            txtEventID.Enabled = false;
            txtEventName.Enabled = false;
            cmbCategory.Enabled = false;
            dtpEventDate.Enabled = false;
            txtVenue.Enabled = false;
            txtDescription.Enabled = false;
            cmbStatus.Enabled = false;
        }

        private void EnableFields()
        {
            txtEventName.Enabled = true;
            cmbCategory.Enabled = true;
            dtpEventDate.Enabled = true;
            txtVenue.Enabled = true;
            txtDescription.Enabled = true;
            cmbStatus.Enabled = true;
        }

        private void ClearFields()
        {
            txtEventID.Clear();
            txtEventName.Clear();
            cmbCategory.SelectedIndex = -1;
            dtpEventDate.Value = DateTime.Now;
            txtVenue.Clear();
            txtDescription.Clear();
            cmbStatus.SelectedIndex = -1;
        }

        // ==================== ADD ====================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            isAdding = true;
            isEditing = false;
            ClearFields();
            EnableFields();
            cmbStatus.SelectedItem = "Upcoming";
            txtEventName.Focus();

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
            if (string.IsNullOrWhiteSpace(txtEventName.Text) ||
                cmbCategory.SelectedIndex == -1 ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO [SportsEvents] (EventName, EventCategory, EventDate, Venue, Description, Status)
                           VALUES (@Name, @Category, @Date, @Venue, @Desc, @Status)";

            SqlParameter[] parameters = {
                new SqlParameter("@Name", txtEventName.Text.Trim()),
                new SqlParameter("@Category", cmbCategory.SelectedItem.ToString()),
                new SqlParameter("@Date", dtpEventDate.Value),
                new SqlParameter("@Venue", txtVenue.Text.Trim()),
                new SqlParameter("@Desc", txtDescription.Text.Trim()),
                new SqlParameter("@Status", cmbStatus.SelectedItem.ToString())
            };

            if (db.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Event saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                DisableFields();
                btnSave.Enabled = false;
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                LoadEvents();
            }
        }

        // ==================== EDIT ====================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEventID.Text))
            {
                MessageBox.Show("Select a record first!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isEditing = true;
            isAdding = false;
            EnableFields();
            txtEventName.Focus();

            btnAdd.Enabled = false;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = false;
        }

        // ==================== UPDATE ====================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEventName.Text) ||
                cmbCategory.SelectedIndex == -1 ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all required fields!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"UPDATE [SportsEvents] SET
                           EventName = @Name, EventCategory = @Category, EventDate = @Date,
                           Venue = @Venue, Description = @Desc, Status = @Status
                           WHERE EventID = @EventID";

            SqlParameter[] parameters = {
                new SqlParameter("@Name", txtEventName.Text.Trim()),
                new SqlParameter("@Category", cmbCategory.SelectedItem.ToString()),
                new SqlParameter("@Date", dtpEventDate.Value),
                new SqlParameter("@Venue", txtVenue.Text.Trim()),
                new SqlParameter("@Desc", txtDescription.Text.Trim()),
                new SqlParameter("@Status", cmbStatus.SelectedItem.ToString()),
                new SqlParameter("@EventID", Convert.ToInt32(txtEventID.Text))
            };

            if (db.ExecuteNonQuery(query, parameters) > 0)
            {
                MessageBox.Show("Event updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                DisableFields();
                btnUpdate.Enabled = false;
                btnAdd.Enabled = true;
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                LoadEvents();
            }
        }

        // ==================== SOFT DELETE (ARCHIVE) ====================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEventID.Text))
            {
                MessageBox.Show("Please select a record to archive!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int eventID = Convert.ToInt32(txtEventID.Text);
            string eventName = txtEventName.Text;

            // Check registrations
            string checkQuery = "SELECT COUNT(*) FROM [EventParticipants] WHERE EventID = @EventID";
            SqlParameter[] checkParams = { new SqlParameter("@EventID", eventID) };
            int regCount = Convert.ToInt32(db.ExecuteQuery(checkQuery, checkParams).Rows[0][0]);

            string msg = regCount > 0 ? $"\n\n⚠️ This event has {regCount} registration(s).\nAll will be archived." : "";

            if (MessageBox.Show($"Archive event: {eventName}?{msg}", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                // STEP 1: Archive registrations if any
                if (regCount > 0)
                {
                    string getRegQuery = @"SELECT EPID, EventID, ParticipantID, TeamName, Position, RegistrationDate
                                 FROM [EventParticipants] 
                                 WHERE EventID = @EventID";

                    SqlParameter[] getRegParams = { new SqlParameter("@EventID", eventID) };
                    DataTable regDt = db.ExecuteQuery(getRegQuery, getRegParams);

                    foreach (DataRow r in regDt.Rows)
                    {
                        // Get event and participant details for archive
                        string getDetailsQuery = @"SELECT e.EventName, p.StudentID, p.FullName
                                         FROM [SportsEvents] e, Participants p
                                         WHERE e.EventID = @EventID AND p.ParticipantID = @ParticipantID";

                        SqlParameter[] detailParams = {
                    new SqlParameter("@EventID", r["EventID"]),
                    new SqlParameter("@ParticipantID", r["ParticipantID"])
                };
                        DataTable detailsDt = db.ExecuteQuery(getDetailsQuery, detailParams);

                        if (detailsDt.Rows.Count > 0)
                        {
                            DataRow details = detailsDt.Rows[0];

                            string archiveRegQuery = @"INSERT INTO EventParticipantsArchive 
                                             (EPID, EventID, ParticipantID, EventName, StudentID, FullName,
                                              TeamName, Position, RegistrationDate, DeletedBy)
                                             VALUES (@EPID, @EventID, @ParticipantID, @EventName, @StudentID,
                                                     @FullName, @Team, @Position, @RegDate, @DeletedBy)";

                            SqlParameter[] archiveParams = {
                        new SqlParameter("@EPID", Convert.ToInt32(r["EPID"])),
                        new SqlParameter("@EventID", Convert.ToInt32(r["EventID"])),
                        new SqlParameter("@ParticipantID", Convert.ToInt32(r["ParticipantID"])),
                        new SqlParameter("@EventName", details["EventName"].ToString()),
                        new SqlParameter("@StudentID", details["StudentID"].ToString()),
                        new SqlParameter("@FullName", details["FullName"].ToString()),
                        new SqlParameter("@Team", r["TeamName"].ToString()),
                        new SqlParameter("@Position", r["Position"].ToString()),
                        new SqlParameter("@RegDate", r["RegistrationDate"]),
                        new SqlParameter("@DeletedBy", "Admin")
                    };

                            db.ExecuteNonQuery(archiveRegQuery, archiveParams);
                        }
                    }

                    // Delete registrations
                    string deleteRegQuery = "DELETE FROM [EventParticipants] WHERE EventID = @EventID";
                    SqlParameter[] deleteRegParams = { new SqlParameter("@EventID", eventID) };
                    db.ExecuteNonQuery(deleteRegQuery, deleteRegParams);
                }

                // STEP 2: Archive event
                string getEventQuery = "SELECT * FROM [SportsEvents] WHERE EventID = @EventID";
                SqlParameter[] getEventParams = { new SqlParameter("@EventID", eventID) };
                DataTable eventDt = db.ExecuteQuery(getEventQuery, getEventParams);

                if (eventDt.Rows.Count > 0)
                {
                    DataRow row = eventDt.Rows[0];

                    string archiveEventQuery = @"INSERT INTO SportsEventsArchive 
                                       (EventID, EventName, EventCategory, EventDate, Venue, Description, Status, DeletedBy)
                                       VALUES (@EventID, @Name, @Category, @Date, @Venue, @Desc, @Status, @DeletedBy)";

                    SqlParameter[] archiveParams = {
                new SqlParameter("@EventID", eventID),
                new SqlParameter("@Name", row["EventName"].ToString()),
                new SqlParameter("@Category", row["EventCategory"].ToString()),
                new SqlParameter("@Date", Convert.ToDateTime(row["EventDate"])),
                new SqlParameter("@Venue", row["Venue"].ToString()),
                new SqlParameter("@Desc", row["Description"].ToString()),
                new SqlParameter("@Status", row["Status"].ToString()),
                new SqlParameter("@DeletedBy", "Admin")
            };

                    if (db.ExecuteNonQuery(archiveEventQuery, archiveParams) > 0)
                    {
                        // Delete event
                        string deleteQuery = "DELETE FROM [SportsEvents] WHERE EventID = @EventID";
                        SqlParameter[] deleteParams = { new SqlParameter("@EventID", eventID) };

                        if (db.ExecuteNonQuery(deleteQuery, deleteParams) > 0)
                        {
                            MessageBox.Show($"Event archived successfully!\n{regCount} registration(s) also archived.",
                                "Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                            LoadEvents();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                LoadEvents();
                return;
            }

            string query = "SELECT * FROM SportsEvents WHERE EventName LIKE @Search OR EventCategory LIKE @Search";
            SqlParameter[] parameters = { new SqlParameter("@Search", "%" + search + "%") };
            dgvEvents.DataSource = db.ExecuteQuery(query, parameters);
        }

        // ==================== GRID CLICK ====================
        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEvents.Rows[e.RowIndex];

                txtEventID.Text = row.Cells["EventID"].Value.ToString();
                txtEventName.Text = row.Cells["EventName"].Value.ToString();
                cmbCategory.SelectedItem = row.Cells["EventCategory"].Value.ToString();
                dtpEventDate.Value = Convert.ToDateTime(row.Cells["EventDate"].Value);
                txtVenue.Text = row.Cells["Venue"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
                cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();

                EnableFields();

                btnAdd.Enabled = false;
                btnSave.Enabled = false;
                btnEdit.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        // ==================== OPEN ARCHIVE ====================
        private void btnArchive_Click(object sender, EventArgs e)
        {
            frmGManageArchive archiveForm = new frmGManageArchive();
            archiveForm.ShowDialog();
            LoadEvents();
        }

        private void dgvEvents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    }
}