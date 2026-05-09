using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmViewParticipantsGames : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        public frmViewParticipantsGames()
        {
            InitializeComponent();
        }
        

        // ==================== LOAD REGISTRATIONS ====================
        private void LoadRegistrations()
        {
            string query = @"SELECT ep.EPID, e.EventName, p.StudentID, p.FullName,
                           ep.TeamName, ep.Position, ep.RegistrationDate
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           ORDER BY ep.RegistrationDate DESC";
            dgvViewParticipantsGames.DataSource = db.ExecuteQuery(query);
        }
        

        private void dgvViewGames_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmViewGames_Load(object sender, EventArgs e)
        {
            LoadRegistrations();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSaecrh_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadRegistrations();
                return;
            }

            string query = @"SELECT ep.EPID, e.EventName, p.StudentID, p.FullName,
                           ep.TeamName, ep.Position, ep.RegistrationDate
                           FROM [EventParticipants] ep
                           JOIN [SportsEvents] e ON ep.EventID = e.EventID
                           JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                           WHERE e.EventName LIKE @Search
                           OR p.StudentID LIKE @Search
                           OR p.FullName LIKE @Search
                           OR ep.TeamName LIKE @Search
                           OR ep.Position LIKE @Search
                           ORDER BY ep.RegistrationDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@Search", "%" + search + "%")
            };

            dgvViewParticipantsGames.DataSource = db.ExecuteQuery(query, parameters);

        }
    }
}
