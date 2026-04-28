using System;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmUserPanel : Form
    {
        private string currentUser;

        public frmUserPanel(string userName)
        {
            InitializeComponent();
            currentUser = userName;
            lblWelcome.Text = $"Welcome, {currentUser}";
        }

        private void btnViewEvents_Click(object sender, EventArgs e)
        {
            frmViewEvents viewEvents = new frmViewEvents();
            viewEvents.ShowDialog();
        }

        private void btnViewParticipants_Click(object sender, EventArgs e)
        {
            frmViewParticipants viewParticipants = new frmViewParticipants();
            viewParticipants.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            frmLogin login = new frmLogin();
            login.Show();
        }
    }
}