using System;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmAdminPanel : Form
    {
        private string currentUser;

        public frmAdminPanel(string userName)
        {
            InitializeComponent();
            currentUser = userName;
            lblWelcome.Text = $"Welcome, Admin: {currentUser}";
        }

        private void btnParticipants_Click(object sender, EventArgs e)
        {
            frmParticipants participantsForm = new frmParticipants();
            participantsForm.ShowDialog();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            frmEvents eventsForm = new frmEvents();
            eventsForm.ShowDialog();
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            frmEventRegistration regForm = new frmEventRegistration();
            regForm.ShowDialog();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            frmRecords recordsForm = new frmRecords();
            recordsForm.ShowDialog();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                frmLogin login = new frmLogin();
                login.Show();
            }
        }
    }
}