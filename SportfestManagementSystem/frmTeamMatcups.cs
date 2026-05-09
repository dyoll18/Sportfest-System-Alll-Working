using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmTeamMatchups : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int selectedEventID = -1;

        public frmTeamMatchups()
        {
            InitializeComponent();
        }

        private void frmTeamMatchups_Load(object sender, EventArgs e)
        {
            LoadTeamEvents();
            ClearMatchup();
        }

        // ==================== LOAD TEAM EVENTS ====================
        private void LoadTeamEvents()
        {
            string query = @"
                SELECT EventID, EventName 
                FROM SportsEvents 
                WHERE Status IN ('Upcoming', 'Ongoing') 
                AND EventCategory IN ('Basketball', 'Volleyball', 'Football', 'Esports')
                ORDER BY EventName";

            DataTable dt = db.ExecuteQuery(query);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No team events found!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cmbEvent.DataSource = dt;
            cmbEvent.DisplayMember = "EventName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.SelectedIndex = -1;
            cmbEvent.Text = "-- Select Team Event --";
        }

        // ==================== EVENT SELECTED ====================
        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null) return;

            // Handle DataRowView
            if (cmbEvent.SelectedValue is DataRowView drv)
            {
                selectedEventID = Convert.ToInt32(drv["EventID"]);
            }
            else if (cmbEvent.SelectedValue is int)
            {
                selectedEventID = (int)cmbEvent.SelectedValue;
            }
            else
            {
                return;
            }

            LoadTeams();
            LoadMatchups();
        }

        // ==================== LOAD TEAMS ====================
        private void LoadTeams()
        {
            lstTeam1.Items.Clear();
            lstTeam2.Items.Clear();

            if (selectedEventID == -1) return;

            string query = @"
                SELECT TeamID, TeamName + ' (Captain: ' + ISNULL(TeamCaptain, 'N/A') + ')' AS Display
                FROM Teams 
                WHERE EventID = @EventID AND IsActive = 1
                AND TeamID NOT IN (
                    SELECT Team1ID FROM TeamMatchups WHERE EventID = @EventID
                    UNION
                    SELECT Team2ID FROM TeamMatchups WHERE EventID = @EventID
                )
                ORDER BY TeamName";

            SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                var item = new TeamItem(
                    Convert.ToInt32(row["TeamID"]),
                    row["Display"].ToString()
                );
                lstTeam1.Items.Add(item);
                lstTeam2.Items.Add(item);
            }

            lblStatus.Text = $"Available Teams: {dt.Rows.Count}";
        }

        // ==================== LOAD EXISTING MATCHUPS ====================
        private void LoadMatchups()
        {
            dgvMatchups.DataSource = null;
            if (selectedEventID == -1) return;

            string query = @"
                SELECT 
                    tm.MatchupID,
                    t1.TeamName AS 'Team 1',
                    t2.TeamName AS 'Team 2',
                    tm.Round,
                    
                    tm.MatchDate
                FROM TeamMatchups tm
                JOIN Teams t1 ON tm.Team1ID = t1.TeamID
                JOIN Teams t2 ON tm.Team2ID = t2.TeamID
                
                WHERE tm.EventID = @EventID
                ORDER BY tm.MatchupID";

            SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvMatchups.DataSource = dt;

            FormatGrid();
        }

        // ==================== CREATE MATCHUP ====================
        private void btnCreateMatchup_Click(object sender, EventArgs e)
        {
            if (lstTeam1.SelectedItem == null || lstTeam2.SelectedItem == null)
            {
                MessageBox.Show("Please select both teams!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var team1 = (TeamItem)lstTeam1.SelectedItem;
            var team2 = (TeamItem)lstTeam2.SelectedItem;

            if (team1.ID == team2.ID)
            {
                MessageBox.Show("Cannot match a team against itself!", "Invalid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string round = txtRound.Text.Trim();
            if (string.IsNullOrEmpty(round)) round = "Round 1";

            // Check if matchup already exists
            string checkQuery = @"
                SELECT COUNT(*) FROM TeamMatchups 
                WHERE EventID = @EventID 
                AND ((Team1ID = @T1 AND Team2ID = @T2) OR (Team1ID = @T2 AND Team2ID = @T1))";

            SqlParameter[] checkParams = {
                new SqlParameter("@EventID", selectedEventID),
                new SqlParameter("@T1", team1.ID),
                new SqlParameter("@T2", team2.ID)
            };

            int exists = Convert.ToInt32(db.ExecuteQuery(checkQuery, checkParams).Rows[0][0]);
            if (exists > 0)
            {
                MessageBox.Show("These teams already have a matchup!", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert matchup
            string query = @"
                INSERT INTO TeamMatchups (EventID, Team1ID, Team2ID, Round, MatchDate)
                VALUES (@EventID, @T1, @T2, @Round, GETDATE())";

            SqlParameter[] parameters = {
                new SqlParameter("@EventID", selectedEventID),
                new SqlParameter("@T1", team1.ID),
                new SqlParameter("@T2", team2.ID),
                new SqlParameter("@Round", round)
            };

            try
            {
                db.ExecuteNonQuery(query, parameters);
                MessageBox.Show($"Matchup created!\n\n{team1.Name} VS {team2.Name}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearMatchup();
                LoadTeams();
                LoadMatchups();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        // ==================== DELETE MATCHUP ====================
        private void btnDeleteMatchup_Click(object sender, EventArgs e)
        {
            if (dgvMatchups.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a matchup to delete!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int matchupID = Convert.ToInt32(dgvMatchups.SelectedRows[0].Cells["MatchupID"].Value);

            if (MessageBox.Show("Delete this matchup?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = "DELETE FROM TeamMatchups WHERE MatchupID = @MatchupID";
                db.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@MatchupID", matchupID)
                });

                LoadTeams();
                LoadMatchups();
            }
        }

        // ==================== CLEAR ====================
        private void ClearMatchup()
        {
            lstTeam1.SelectedIndex = -1;
            lstTeam2.SelectedIndex = -1;
            txtRound.Text = "Round 1";
        }

        // ==================== FORMAT GRID ====================
        private void FormatGrid()
        {
            dgvMatchups.ScrollBars = ScrollBars.Both;
            dgvMatchups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (dgvMatchups.Columns["MatchupID"] != null)
                dgvMatchups.Columns["MatchupID"].Visible = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTeams();
            LoadMatchups();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // ==================== HELPER CLASS ====================
    public class TeamItem
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public TeamItem(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}