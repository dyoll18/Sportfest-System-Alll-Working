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
            lblWelcome.Text = $"Welcome,{currentUser}";
        }

        private void btnParticipants_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRegistration_Click(object sender, EventArgs e)
        {
            
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            
        }

        private void frmAdminPanel_Load(object sender, EventArgs e)
        {
            
        }
        private void btnEventStatus_Click(object sender, EventArgs e)
        {
            frmGameStatus statusForm = new frmGameStatus();
            statusForm.ShowDialog();
        }

        private void btnMatchups_Click(object sender, EventArgs e)
        {
            frmMatchups matchupsForm = new frmMatchups();
            matchupsForm.ShowDialog();
        }

        private void btnMedalists_Click(object sender, EventArgs e)
        {
            frmMedalists medalistsForm = new frmMedalists();
            medalistsForm.ShowDialog();
        }
        private void btnParticipants_Click_1(object sender, EventArgs e)
        {
            frmPlayerManagement participantsForm = new frmPlayerManagement();
            participantsForm.ShowDialog();
        }

        private void btnEvents_Click_1(object sender, EventArgs e)
        {
            frmGameManagement eventsForm = new frmGameManagement();
            eventsForm.ShowDialog();
        }

        

        private void btnRegistration_Click_1(object sender, EventArgs e)
        {
            frmGameRegistration regForm = new frmGameRegistration();
            regForm.ShowDialog();
        }

        

        private void btnLogout_Click_2(object sender, EventArgs e)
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

        private void btnReports_Click_1(object sender, EventArgs e)
        {
            frmReports reportsForm = new frmReports();
            reportsForm.ShowDialog();
        }

        private void btnEventStatus_Click_1(object sender, EventArgs e)
        {
            frmGameStatus statusForm = new frmGameStatus();
            statusForm.ShowDialog();
        }

        private void btnMatchups_Click_1(object sender, EventArgs e)
        {
            frmMatchups matchupsForm = new frmMatchups();
            matchupsForm.ShowDialog();
        }

        private void btnMedalists_Click_1(object sender, EventArgs e)
        {
            frmMedalists medalistsForm = new frmMedalists();
            medalistsForm.ShowDialog();
        }

        private void btnSetMatchups_Click(object sender, EventArgs e)
        {
            frmSetMatchups form = new frmSetMatchups();
            form.ShowDialog();
        }

        private void btnAwardMedals_Click(object sender, EventArgs e)
        {
            frmAwardMedals form = new frmAwardMedals();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmRegisterTeam form = new frmRegisterTeam();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmTeamMatchups form = new frmTeamMatchups();
            form.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}