using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmLogin : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        public static int LoggedInUserID { get; set; }  // Static to access from anywhere
        public static string LoggedInUsername { get; set; }
        public static string LoggedInFullName { get; set; }
        public static string LoggedInRole { get; set; }

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Set focus to username
            txtUsername.Focus();
        }

        // ==================== LOGIN ====================
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get UserID, Role, FullName
            string query = "SELECT UserID, Role, FullName FROM [Users] WHERE Username = @Username AND Password = @Password";

            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password)
            };

            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                // Store login info
                LoggedInUserID = Convert.ToInt32(dt.Rows[0]["UserID"]);
                LoggedInRole = dt.Rows[0]["Role"].ToString();
                LoggedInFullName = dt.Rows[0]["FullName"].ToString();
                LoggedInUsername = username;

                MessageBox.Show($"Welcome, {LoggedInFullName}!", "Login Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (LoggedInRole == "Admin")
                {
                    frmAdminPanel adminPanel = new frmAdminPanel(LoggedInFullName);
                    this.Hide();
                    adminPanel.Show();
                }
                else
                {
                    frmUserPanel userPanel = new frmUserPanel(LoggedInFullName);
                    this.Hide();
                    userPanel.Show();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        // ==================== REGISTER ====================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegisterUser registerForm = new frmRegisterUser();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                // Registration successful - optional: auto-fill username
                txtUsername.Focus();
            }
        }

        // ==================== FORGOT PASSWORD ====================
        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            frmForgotPassword passwordForm = new frmForgotPassword();
            passwordForm.ShowDialog();
        }

        // ==================== EXIT ====================
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}