using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmRegisterUser : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmRegisterUser()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            // Set placeholders
            SetPlaceholder(txtUsername, "Enter username (4-20 characters)");
            SetPlaceholder(txtPassword, "Enter password (min 6 characters)", true);
            SetPlaceholder(txtConfirmPassword, "Confirm password", true);

            // Populate security questions
            cboSecurityQuestion.Items.AddRange(new string[]
            {
                "What is your mother's maiden name?",
                "What was the name of your first pet?",
                "What is your favorite sport?",
                "What city were you born in?",
                "What is your favorite food?",
                "What was your childhood nickname?"
            });
        }

        // ==================== PLACEHOLDER HELPERS ====================
        private void SetPlaceholder(TextBox txt, string text, bool isPassword = false)
        {
            txt.Text = text;
            txt.ForeColor = System.Drawing.Color.Gray;
            if (isPassword) txt.UseSystemPasswordChar = false;
        }

        private void RemovePlaceholder(TextBox txt, bool isPassword = false)
        {
            if (txt.ForeColor == System.Drawing.Color.Gray)
            {
                txt.Text = "";
                txt.ForeColor = System.Drawing.Color.Black;
                if (isPassword) txt.UseSystemPasswordChar = true;
            }
        }

        private void RestorePlaceholder(TextBox txt, string text, bool isPassword = false)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.Text = text;
                txt.ForeColor = System.Drawing.Color.Gray;
                if (isPassword) txt.UseSystemPasswordChar = false;
            }
        }

        // ==================== PLACEHOLDER EVENTS ====================
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(txtUsername);
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            RestorePlaceholder(txtUsername, "Enter username (4-20 characters)");
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(txtPassword, true);
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            RestorePlaceholder(txtPassword, "Enter password (min 6 characters)", true);
        }

        private void txtConfirmPassword_Enter(object sender, EventArgs e)
        {
            RemovePlaceholder(txtConfirmPassword, true);
        }

        private void txtConfirmPassword_Leave(object sender, EventArgs e)
        {
            RestorePlaceholder(txtConfirmPassword, "Confirm password", true);
        }

        // ==================== REGISTER BUTTON ====================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Get clean values (skip placeholders)
            string username = GetValue(txtUsername, "Enter username (4-20 characters)");
            string password = GetValue(txtPassword, "Enter password (min 6 characters)");
            string confirmPass = GetValue(txtConfirmPassword, "Confirm password");
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contact = txtContact.Text.Trim();
            string secQuestion = cboSecurityQuestion.Text.Trim();
            string secAnswer = txtSecurityAnswer.Text.Trim();

            // ========== VALIDATION ==========
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(confirmPass))
            {
                MessageBox.Show("Please confirm your password!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Please enter your full name!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(secQuestion))
            {
                MessageBox.Show("Please select a security question!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboSecurityQuestion.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(secAnswer))
            {
                MessageBox.Show("Please answer the security question!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSecurityAnswer.Focus();
                return;
            }

            // Username length
            if (username.Length < 4 || username.Length > 20)
            {
                MessageBox.Show("Username must be 4-20 characters!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Password length
            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Password match
            if (password != confirmPass)
            {
                MessageBox.Show("Passwords do not match!", "Mismatch",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            // Email format
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Please enter a valid email!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // ========== CHECK EXISTS ==========
            string checkUser = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
            int userExists = Convert.ToInt32(db.ExecuteQuery(checkUser,
                new SqlParameter[] { new SqlParameter("@Username", username) }).Rows[0][0]);

            if (userExists > 0)
            {
                MessageBox.Show("Username already exists!", "Exists",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // ========== INSERT ==========
            try
            {
                string insertQuery = @"INSERT INTO Users 
                    (Username, Password, Role, FullName, Email, ContactNumber, 
                     SecurityQuestion, SecurityAnswer, DateCreated, IsActive)
                    VALUES 
                    (@Username, @Password, 'User', @FullName, @Email, @Contact, 
                     @SecQuestion, @SecAnswer, GETDATE(), 1)";

                SqlParameter[] insertParams = {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@FullName", fullName),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Contact", string.IsNullOrEmpty(contact) ? (object)DBNull.Value : contact),
                    new SqlParameter("@SecQuestion", secQuestion),
                    new SqlParameter("@SecAnswer", secAnswer)
                };

                int result = db.ExecuteNonQuery(insertQuery, insertParams);

                if (result > 0)
                {
                    MessageBox.Show(
                        $"Account created successfully!\n\n" +
                        $"Username: {username}\n" +
                        $"Name: {fullName}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper to get value skipping placeholder
        private string GetValue(TextBox txt, string placeholder)
        {
            return txt.Text == placeholder ? "" : txt.Text.Trim();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}