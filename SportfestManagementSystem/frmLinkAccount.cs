using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmLinkAccount : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int currentUserID;
        private int foundParticipantID = -1;

        public frmLinkAccount(int userID)
        {
            InitializeComponent();
            currentUserID = userID;
        }

        private void frmLinkAccount_Load(object sender, EventArgs e)
        {
            lblResult.Text = "Enter your Student ID to find your participant record.";
            btnLink.Enabled = false;
        }

        // ==================== SEARCH PARTICIPANT ====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string studentID = txtStudentID.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentID))
            {
                MessageBox.Show("Please enter a Student ID!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"SELECT ParticipantID, StudentID, FullName, Course, 
                           YearLevel, Gender, ContactNumber, Email
                           FROM Participants 
                           WHERE StudentID = @StudentID";

            SqlParameter[] parameters = { new SqlParameter("@StudentID", studentID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
            {
                lblResult.Text = "No participant found with that Student ID.\n\n" +
                    "Please contact an administrator to register you as a participant.";
                dgvParticipant.DataSource = null;
                btnLink.Enabled = false;
                foundParticipantID = -1;
                return;
            }

            dgvParticipant.DataSource = dt;
            foundParticipantID = Convert.ToInt32(dt.Rows[0]["ParticipantID"]);

            string name = dt.Rows[0]["FullName"].ToString();
            string course = dt.Rows[0]["Course"].ToString();

            lblResult.Text = $"Found: {name}\nCourse: {course}\nClick LINK to connect this to your account.";
            btnLink.Enabled = true;
        }

        // ==================== LINK ACCOUNTS ====================
        private void btnLink_Click(object sender, EventArgs e)
        {
            if (foundParticipantID == -1) return;

            try
            {
                // Get user's email and contact from Users table
                string getUserQuery = "SELECT Email, ContactNumber, FullName FROM Users WHERE UserID = @UserID";
                SqlParameter[] getUserParams = { new SqlParameter("@UserID", currentUserID) };
                DataTable userDt = db.ExecuteQuery(getUserQuery, getUserParams);

                if (userDt.Rows.Count == 0)
                {
                    MessageBox.Show("User not found!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string userEmail = userDt.Rows[0]["Email"]?.ToString() ?? "";
                string userContact = userDt.Rows[0]["ContactNumber"]?.ToString() ?? "";
                string userFullName = userDt.Rows[0]["FullName"]?.ToString() ?? "";

                // DEBUG: Show what we're about to update
                MessageBox.Show($"Updating Participant {foundParticipantID} with:\nEmail: {userEmail}\nContact: {userContact}",
                    "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Update participant with user's contact info
                string updateQuery = @"UPDATE Participants SET 
                                     Email = @Email,
                                     ContactNumber = @Contact
                                     WHERE ParticipantID = @ParticipantID";

                SqlParameter[] updateParams = {
                    new SqlParameter("@Email", string.IsNullOrEmpty(userEmail) ? (object)DBNull.Value : userEmail),
                    new SqlParameter("@Contact", string.IsNullOrEmpty(userContact) ? (object)DBNull.Value : userContact),
                    new SqlParameter("@ParticipantID", foundParticipantID)
                };

                int result = db.ExecuteNonQuery(updateQuery, updateParams);

                if (result > 0)
                {
                    MessageBox.Show("Account linked successfully!\n\n" +
                        "Your profile is now connected to your participant record.",
                        "Linked", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Update failed! No rows affected.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error linking: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // ==================== CANCEL ====================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Search on Enter key
        private void txtStudentID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
    }
}