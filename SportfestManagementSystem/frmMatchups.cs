using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmMatchups : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmMatchups()
        {
            InitializeComponent();
        }

        private void frmMatchups_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void LoadEvents()
        {
            string query = "SELECT EventID, EventName FROM SportsEvents WHERE Status IN ('Upcoming', 'Ongoing') ORDER BY EventName";
            DataTable dt = db.ExecuteQuery(query);
            cmbEvent.DataSource = dt;
            cmbEvent.DisplayMember = "EventName";
            cmbEvent.ValueMember = "EventID";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null) return;

            int eventID = Convert.ToInt32(cmbEvent.SelectedValue);

            // Get event category to determine if team or individual
            string catQuery = "SELECT EventCategory FROM SportsEvents WHERE EventID = @EventID";
            DataTable catDt = db.ExecuteQuery(catQuery, new SqlParameter[] { new SqlParameter("@EventID", eventID) });
            string category = catDt.Rows[0]["EventCategory"].ToString();

            // Team sports vs Individual sports
            bool isTeamSport = IsTeamSport(category);

            string query;
            if (isTeamSport)
            {
                // Show teams matchup
                query = @"
                    SELECT 
                        ep.TeamName AS 'Team/Player 1',
                        p1.FullName AS 'Representative',
                        'VS' AS 'VS',
                        ep2.TeamName AS 'Team/Player 2',
                        p2.FullName AS 'Representative 2',
                        se.EventName AS 'Event',
                        se.EventDate AS 'Date',
                        se.Venue
                    FROM EventParticipants ep
                    JOIN Participants p1 ON ep.ParticipantID = p1.ParticipantID
                    JOIN SportsEvents se ON ep.EventID = se.EventID
                    CROSS JOIN EventParticipants ep2
                    JOIN Participants p2 ON ep2.ParticipantID = p2.ParticipantID
                    WHERE ep.EventID = @EventID 
                    AND ep2.EventID = @EventID
                    AND ep.EPID < ep2.EPID
                    AND ep.TeamName IS NOT NULL AND ep.TeamName <> ''
                    AND ep2.TeamName IS NOT NULL AND ep2.TeamName <> ''
                    ORDER BY ep.TeamName";
            }
            else
            {
                // Show individual player matchup
                query = @"
                    SELECT 
                        p1.FullName AS 'Player 1',
                        p1.Course AS 'Course 1',
                        p1.YearLevel AS 'Year 1',
                        'VS' AS 'VS',
                        p2.FullName AS 'Player 2',
                        p2.Course AS 'Course 2',
                        p2.YearLevel AS 'Year 2',
                        se.EventName AS 'Event',
                        se.EventDate AS 'Date'
                    FROM EventParticipants ep
                    JOIN Participants p1 ON ep.ParticipantID = p1.ParticipantID
                    JOIN SportsEvents se ON ep.EventID = se.EventID
                    CROSS JOIN EventParticipants ep2
                    JOIN Participants p2 ON ep2.ParticipantID = p2.ParticipantID
                    WHERE ep.EventID = @EventID 
                    AND ep2.EventID = @EventID
                    AND ep.EPID < ep2.EPID
                    ORDER BY p1.FullName";
            }

            SqlParameter[] parameters = { new SqlParameter("@EventID", eventID) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvMatchups.DataSource = dt;

            FormatColumns();
        }
        
        private bool IsTeamSport(string category)
        {
            string[] teamSports = { "Basketball", "Volleyball", "Football", "Esports" };
            return Array.Exists(teamSports, s => s.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        private void FormatColumns()
        {
            dgvMatchups.ScrollBars = ScrollBars.Both;
            dgvMatchups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEvents();
            btnLoad_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}