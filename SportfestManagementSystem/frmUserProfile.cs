using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmUserProfile : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int currentUserID;
        private string currentUsername;
        private int currentParticipantID = -1;

        public frmUserProfile(int userID, string username)
        {
            InitializeComponent();
            currentUserID = userID;
            currentUsername = username;
        }

        private void frmUserProfile_Load(object sender, EventArgs e)
        {
            LoadUserProfile();
            LoadUserGames();

        }


        // ==================== LOAD USER INFO ====================
        private void LoadUserProfile()
        {
            string query = @"SELECT Username, FullName, Email, ContactNumber, DateCreated 
                           FROM Users WHERE UserID = @UserID";
            SqlParameter[] parameters = { new SqlParameter("@UserID", currentUserID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                lblUsername.Text = "Username: " + row["Username"].ToString();
                lblFullName.Text = "Full Name: " + row["FullName"].ToString();
                lblEmail.Text = "Email: " + (row["Email"]?.ToString() ?? "N/A");
                lblContact.Text = "Contact: " + (row["ContactNumber"]?.ToString() ?? "N/A");

                if (row["DateCreated"] != DBNull.Value)
                    lblMemberSince.Text = "Member Since: " + Convert.ToDateTime(row["DateCreated"]).ToString("MMMM dd, yyyy");
                else
                    lblMemberSince.Text = "Member Since: N/A";
            }
            else
            {
                lblUsername.Text = "Username: " + currentUsername;
                lblFullName.Text = "Full Name: N/A";
                lblEmail.Text = "Email: N/A";
                lblContact.Text = "Contact: N/A";
                lblMemberSince.Text = "Member Since: N/A";
            }
        }

        // ==================== LOAD USER'S GAME PARTICIPATIONS ====================
        private void LoadUserGames()
        {
            // Try to find participant by matching email or contact
            string getParticipantQuery = @"
                SELECT TOP 1 p.ParticipantID 
                FROM Participants p
                INNER JOIN Users u ON 
                    (p.Email = u.Email AND u.Email IS NOT NULL AND u.Email <> '')
                    OR (p.ContactNumber = u.ContactNumber AND u.ContactNumber IS NOT NULL AND u.ContactNumber <> '')
                WHERE u.UserID = @UserID";

            SqlParameter[] getParams = { new SqlParameter("@UserID", currentUserID) };
            DataTable participantDt = db.ExecuteQuery(getParticipantQuery, getParams);

            // If no match found, show link option
            if (participantDt.Rows.Count == 0 || participantDt.Rows[0]["ParticipantID"] == DBNull.Value)
            {
                currentParticipantID = -1;
                ShowLinkOption();
                return;
            }

            currentParticipantID = Convert.ToInt32(participantDt.Rows[0]["ParticipantID"]);
            LoadGamesData(currentParticipantID);
        }

        // ==================== SHOW LINK OPTION ====================
        private void ShowLinkOption()
        {
            lblNoGames.Text = "Your account is not linked to a participant profile.\n\n" +
                "Click 'Link Account' to connect your existing participant record.";
            lblNoGames.Visible = true;
            dgvGames.Visible = false;
            lblStats.Text = "No statistics available";
            lblStats.Visible = true;

            // Show link button, hide unlink button
            btnLinkAccount.Visible = true;
            btnUnlinkAccount.Visible = false;
        }

        // ==================== LOAD GAMES DATA ====================
        private void LoadGamesData(int participantID)
        {
            // Load all game participations with results
            string query = @"
                SELECT 
                    se.EventName,
                    se.EventCategory,
                    se.EventDate,
                    se.Venue,
                    ep.TeamName,
                    ep.Position,
                    ep.RegistrationDate,
                    se.Status AS EventStatus,
                    ISNULL(er.Score, 'Not Yet Recorded') AS Score,
                    ISNULL(CAST(er.Ranking AS NVARCHAR), 'N/A') AS Ranking,
                    ISNULL(er.Remarks, 'N/A') AS Remarks
                FROM EventParticipants ep
                INNER JOIN SportsEvents se ON ep.EventID = se.EventID
                LEFT JOIN EventResults er ON ep.EventID = er.EventID AND ep.ParticipantID = er.ParticipantID
                WHERE ep.ParticipantID = @ParticipantID
                ORDER BY se.EventDate DESC, ep.RegistrationDate DESC";

            SqlParameter[] parameters = { new SqlParameter("@ParticipantID", participantID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                dgvGames.DataSource = dt;
                lblNoGames.Visible = false;
                dgvGames.Visible = true;

                // Show unlink button, hide link button
                btnLinkAccount.Visible = false;
                btnUnlinkAccount.Visible = true;

                // Format columns
                FormatGridColumns();

                // Calculate statistics
                int totalGames = dt.Rows.Count;
                int completedGames = 0;
                int upcomingGames = 0;
                int hasResults = 0;

                foreach (DataRow row in dt.Rows)
                {
                    string status = row["EventStatus"]?.ToString() ?? "";
                    if (status == "Completed") completedGames++;
                    if (status == "Upcoming" || status == "Ongoing") upcomingGames++;

                    string score = row["Score"]?.ToString() ?? "";
                    if (score != "Not Yet Recorded" && score != "N/A") hasResults++;
                }

                lblStats.Text = $"Total: {totalGames} | Completed: {completedGames} | Upcoming: {upcomingGames} | With Results: {hasResults}";
                lblStats.Visible = true;
            }
            else
            {
                ShowNoGames("You haven't registered for any events yet!");
                btnUnlinkAccount.Visible = true;
            }
        }

        // ==================== LINK ACCOUNT BUTTON CLICK ====================
        private void btnLinkAccount_Click(object sender, EventArgs e)
        {
            frmLinkAccount linkForm = new frmLinkAccount(currentUserID);

            if (linkForm.ShowDialog() == DialogResult.OK)
            {
                // Force full reload of profile data
                this.Refresh();
                LoadUserProfile();  // Reload user info too
                LoadUserGames();    // This will now find the linked participant

                // Debug: Show if participant was found
                string checkQuery = @"
            SELECT p.ParticipantID, p.FullName 
            FROM Participants p
            INNER JOIN Users u ON 
                (p.Email = u.Email AND u.Email IS NOT NULL AND u.Email <> '')
                OR (p.ContactNumber = u.ContactNumber AND u.ContactNumber IS NOT NULL AND u.ContactNumber <> '')
            WHERE u.UserID = @UserID";

                SqlParameter[] checkParams = { new SqlParameter("@UserID", currentUserID) };
                DataTable checkDt = db.ExecuteQuery(checkQuery, checkParams);

                if (checkDt.Rows.Count > 0)
                {
                    string name = checkDt.Rows[0]["FullName"].ToString();
                    MessageBox.Show($"Linked to: {name}", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Still not linked! Email/Contact might not match.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // ==================== UNLINK ACCOUNT BUTTON CLICK ====================
        private void btnUnlinkAccount_Click(object sender, EventArgs e)
        {
            if (currentParticipantID == -1)
            {
                MessageBox.Show("No participant is currently linked!", "Not Linked",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to unlink your account?\n\n" +
                "Your game history will no longer appear in your profile.\n" +
                "You can link again anytime.",
                "Confirm Unlink",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Clear email and contact from participant to break the link
                string unlinkQuery = @"UPDATE Participants SET 
                                     Email = NULL,
                                     ContactNumber = NULL
                                     WHERE ParticipantID = @ParticipantID";

                SqlParameter[] unlinkParams = {
                    new SqlParameter("@ParticipantID", currentParticipantID)
                };

                if (db.ExecuteNonQuery(unlinkQuery, unlinkParams) > 0)
                {
                    MessageBox.Show("Account unlinked successfully!", "Unlinked",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    currentParticipantID = -1;
                    ShowLinkOption();
                }
            }
        }

        // ==================== HELPER: SHOW NO GAMES MESSAGE ====================
        private void ShowNoGames(string message)
        {
            lblNoGames.Text = message;
            lblNoGames.Visible = true;
            dgvGames.Visible = false;
            lblStats.Text = "No game statistics available";
            lblStats.Visible = true;
        }

        // ==================== FORMAT GRID COLUMNS ====================
        private void FormatGridColumns()
        {
            if (dgvGames.Columns["EventName"] != null)
                dgvGames.Columns["EventName"].HeaderText = "Event";
            if (dgvGames.Columns["EventCategory"] != null)
                dgvGames.Columns["EventCategory"].HeaderText = "Category";
            if (dgvGames.Columns["EventDate"] != null)
                dgvGames.Columns["EventDate"].HeaderText = "Date";
            if (dgvGames.Columns["Venue"] != null)
                dgvGames.Columns["Venue"].HeaderText = "Venue";
            if (dgvGames.Columns["TeamName"] != null)
                dgvGames.Columns["TeamName"].HeaderText = "Team";
            if (dgvGames.Columns["Position"] != null)
                dgvGames.Columns["Position"].HeaderText = "Position";
            if (dgvGames.Columns["RegistrationDate"] != null)
                dgvGames.Columns["RegistrationDate"].HeaderText = "Registered On";
            if (dgvGames.Columns["EventStatus"] != null)
                dgvGames.Columns["EventStatus"].HeaderText = "Status";
            if (dgvGames.Columns["Score"] != null)
                dgvGames.Columns["Score"].HeaderText = "Score";
            if (dgvGames.Columns["Ranking"] != null)
                dgvGames.Columns["Ranking"].HeaderText = "Rank";
            if (dgvGames.Columns["Remarks"] != null)
                dgvGames.Columns["Remarks"].HeaderText = "Remarks";

            
        }

        // ==================== REFRESH ====================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUserGames();
            MessageBox.Show("Profile refreshed!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ==================== CLOSE ====================
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Empty handler
        }
    }
}