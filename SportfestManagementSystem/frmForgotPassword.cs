using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmForgotPassword : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int foundUserID = -1;

        public frmForgotPassword()
        {
            InitializeComponent();
        }

        private void frmForgotPassword_Load(object sender, EventArgs e)
        {
            // Show only verify panel initially
            pnlVerify.Visible = true;
            pnlSecurityQuestion.Visible = false;
            pnlReset.Visible = false;
        }

        // ==================== STEP 1: VERIFY USERNAME ====================
        private void btnVerifyUsername_Click(object sender, EventArgs e)
        {
           
        }

        // ==================== STEP 2: VERIFY SECURITY ANSWER ====================
        private void btnVerifyAnswer_Click(object sender, EventArgs e)
        {
            
        }

        // ==================== STEP 3: RESET PASSWORD ====================
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            
        }

        // ==================== CANCEL ====================
        private void btnCancel_Click(object sender, EventArgs e)
        {
            
        }

        // ==================== BACK BUTTON ====================
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (pnlReset.Visible)
            {
                // From reset back to security question
                pnlReset.Visible = false;
                pnlSecurityQuestion.Visible = true;
                pnlVerify.Visible = false;
                txtNewPassword.Clear();
                txtConfirmNewPassword.Clear();
            }
            else if (pnlSecurityQuestion.Visible)
            {
                // From security question back to username
                pnlSecurityQuestion.Visible = false;
                pnlVerify.Visible = true;
                pnlReset.Visible = false;
                txtSecurityAnswer.Clear();
                txtUsername.SelectAll();
                txtUsername.Focus();
            }
        }

        private void btnBack2_Click(object sender, EventArgs e)
        {
            if (pnlReset.Visible)
            {
                // From reset back to security question
                pnlReset.Visible = false;
                pnlSecurityQuestion.Visible = true;
                pnlVerify.Visible = false;
                txtNewPassword.Clear();
                txtConfirmNewPassword.Clear();
            }
            else if (pnlSecurityQuestion.Visible)
            {
                // From security question back to username
                pnlSecurityQuestion.Visible = false;
                pnlVerify.Visible = true;
                pnlReset.Visible = false;
                txtSecurityAnswer.Clear();
                txtUsername.SelectAll();
                txtUsername.Focus();
            }
        }

        private void btnVerifyUsername_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if user exists
            string query = "SELECT UserID, SecurityQuestion FROM Users WHERE Username = @Username AND IsActive = 1";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Username not found or account is inactive!", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            foundUserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string securityQuestion = dt.Rows[0]["SecurityQuestion"]?.ToString();

            if (string.IsNullOrWhiteSpace(securityQuestion))
            {
                MessageBox.Show("This account has no security question set!\n\nPlease contact the administrator.",
                    "No Security Question", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Show security question
            lblSecurityQuestion.Text = securityQuestion;
            pnlVerify.Visible = false;
            pnlSecurityQuestion.Visible = true;
            pnlReset.Visible = false;
        }

        private void btnVerifyAnswer_Click_1(object sender, EventArgs e)
        {
            string answer = txtSecurityAnswer.Text.Trim();

            if (string.IsNullOrWhiteSpace(answer))
            {
                MessageBox.Show("Please enter your security answer!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verify answer
            string query = "SELECT SecurityAnswer FROM Users WHERE UserID = @UserID";
            SqlParameter[] parameters = { new SqlParameter("@UserID", foundUserID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("User not found!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string correctAnswer = dt.Rows[0]["SecurityAnswer"]?.ToString() ?? "";

            if (answer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                // Answer is correct - show reset panel
                pnlVerify.Visible = false;
                pnlSecurityQuestion.Visible = false;
                pnlReset.Visible = true;
            }
            else
            {
                MessageBox.Show("Incorrect security answer! Please try again.", "Incorrect",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSecurityAnswer.SelectAll();
                txtSecurityAnswer.Focus();
            }
        }

        private void btnResetPassword_Click_1(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmNewPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter a new password!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!", "Mismatch",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmNewPassword.Focus();
                return;
            }

            // Update password
            try
            {
                string updateQuery = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";
                SqlParameter[] updateParams = {
                    new SqlParameter("@Password", newPassword),
                    new SqlParameter("@UserID", foundUserID)
                };

                int result = db.ExecuteNonQuery(updateQuery, updateParams);

                if (result > 0)
                {
                    MessageBox.Show("Password reset successfully!\n\nYou can now login with your new password.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to reset password! Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}