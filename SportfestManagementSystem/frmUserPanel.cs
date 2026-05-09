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
            
        }

        private void btnViewParticipants_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
           
        }

        private void frmUserPanel_Load(object sender, EventArgs e)
        {

        }

        private void btnViewEvents_Click_1(object sender, EventArgs e)
        {
            frmGameStatus viewGames = new frmGameStatus();
            viewGames.ShowDialog();
        }

        private void btnMyProfile_Click(object sender, EventArgs e)
        {
            frmUserProfile profile = new frmUserProfile(
        frmLogin.LoggedInUserID,
        frmLogin.LoggedInUsername
    );
            profile.ShowDialog();
        }

        private void btnViewParticipant_Click(object sender, EventArgs e)
        {
            frmMatchups matchupsForm = new frmMatchups();
            matchupsForm.ShowDialog();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            frmViewParticipantsGames archiveForm = new frmViewParticipantsGames();
            archiveForm.ShowDialog();
            
        }

        private void btnMedalists_Click(object sender, EventArgs e)
        {
            frmMedalists medalistsForm = new frmMedalists();
            medalistsForm.ShowDialog();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }
    }
}