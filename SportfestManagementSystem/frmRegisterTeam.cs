using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmRegisterTeam : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int selectedEventID = -1;

        public frmRegisterTeam()
        {
            InitializeComponent();
        }

        private void frmRegisterTeam_Load(object sender, EventArgs e)
        {
            LoadEvents();
            LoadExistingTeams();
            ClearFields();
        }

        // ==================== LOAD EVENTS ====================
        private void LoadEvents()
        {
            string query = "SELECT EventID, EventName FROM SportsEvents WHERE Status IN ('Upcoming', 'Ongoing') ORDER BY EventName";
            DataTable dt = db.ExecuteQuery(query);
            cmbEvent.DataSource = dt;
            cmbEvent.DisplayMember = "EventName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.SelectedIndex = -1;
            selectedEventID = -1;
        }

        // ==================== LOAD EXISTING TEAMS ====================
        private void LoadExistingTeams()
        {
            string query = @"
                SELECT 
                    t.TeamID,
                    t.TeamName,
                    t.TeamCaptain,
                    se.EventName,
                    COUNT(ep.EPID) AS 'Members',
                    t.CreatedDate
                FROM Teams t
                LEFT JOIN SportsEvents se ON t.EventID = se.EventID
                LEFT JOIN EventParticipants ep ON ep.TeamID = t.TeamID
                WHERE t.IsActive = 1
                GROUP BY t.TeamID, t.TeamName, t.TeamCaptain, se.EventName, t.CreatedDate
                ORDER BY t.CreatedDate DESC";

            DataTable dt = db.ExecuteQuery(query);
            dgvTeams.DataSource = dt;
            FormatTeamGrid();
        }

        // ==================== SEARCH TEAMS ====================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(search))
            {
                LoadExistingTeams(); // Load all teams if search is empty
                return;
            }

            string query = @"
                SELECT 
                    t.TeamID,
                    t.TeamName,
                    t.TeamCaptain,
                    se.EventName,
                    COUNT(ep.EPID) AS 'Members',
                    t.CreatedDate
                FROM Teams t
                LEFT JOIN SportsEvents se ON t.EventID = se.EventID
                LEFT JOIN EventParticipants ep ON ep.TeamID = t.TeamID
                WHERE t.IsActive = 1
                AND (t.TeamName LIKE @Search 
                     OR t.TeamCaptain LIKE @Search 
                     OR se.EventName LIKE @Search)
                GROUP BY t.TeamID, t.TeamName, t.TeamCaptain, se.EventName, t.CreatedDate
                ORDER BY t.CreatedDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@Search", "%" + search + "%")
            };

            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvTeams.DataSource = dt;
            FormatTeamGrid();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No teams found matching your search!", "No Results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== LOAD AVAILABLE PLAYERS ====================
        private void LoadAvailablePlayers()
        {
            lstAvailablePlayers.Items.Clear();

            if (selectedEventID == -1) return;

            try
            {
                string query = @"
                SELECT 
                    ep.EPID,
                    p.StudentID + ' - ' + p.FullName AS Display
                FROM EventParticipants ep
                JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                WHERE ep.EventID = @EventID
                AND (ep.TeamID IS NULL OR ep.TeamID = 0)
                ORDER BY p.FullName";

                SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
                DataTable dt = db.ExecuteQuery(query, parameters);

                foreach (DataRow row in dt.Rows)
                {
                    lstAvailablePlayers.Items.Add(new PlayerItem(
                        Convert.ToInt32(row["EPID"]),
                        row["Display"].ToString()
                    ));
                }

                lblAvailable.Text = $"Available Players: {lstAvailablePlayers.Items.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading players: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== EVENT CHANGED ====================
        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null) return;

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

            LoadAvailablePlayers();
        }

        // ==================== SAVE TEAM ====================
        private void btnSaveTeam_Click(object sender, EventArgs e)
        {
            string teamName = txtTeamName.Text.Trim();
            string captain = txtCaptain.Text.Trim();

            if (string.IsNullOrWhiteSpace(teamName))
            {
                MessageBox.Show("Please enter a team name!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTeamName.Focus();
                return;
            }

            if (selectedEventID == -1)
            {
                MessageBox.Show("Please select an event!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEvent.Focus();
                return;
            }

            // Check if team name exists
            string checkQuery = "SELECT COUNT(*) FROM Teams WHERE TeamName = @TeamName";
            int exists = Convert.ToInt32(db.ExecuteQuery(checkQuery,
                new SqlParameter[] { new SqlParameter("@TeamName", teamName) }).Rows[0][0]);

            if (exists > 0)
            {
                MessageBox.Show("Team name already exists!", "Duplicate",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Insert team
            string insertQuery = @"
            INSERT INTO Teams (TeamName, TeamCaptain, EventID)
            VALUES (@Name, @Captain, @EventID);
            SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@Name", teamName),
                new SqlParameter("@Captain", string.IsNullOrEmpty(captain) ? (object)DBNull.Value : captain),
                new SqlParameter("@EventID", selectedEventID)
            };

            try
            {
                DataTable dt = db.ExecuteQuery(insertQuery, parameters);
                int newTeamID = Convert.ToInt32(dt.Rows[0][0]);

                // Add selected players to team
                foreach (PlayerItem player in lstSelectedPlayers.Items)
                {
                    string updateQuery = "UPDATE EventParticipants SET TeamID = @TeamID WHERE EPID = @EPID";
                    db.ExecuteNonQuery(updateQuery, new SqlParameter[] {
                        new SqlParameter("@TeamID", newTeamID),
                        new SqlParameter("@EPID", player.ID)
                    });
                }

                MessageBox.Show($"Team '{teamName}' created with {lstSelectedPlayers.Items.Count} players!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadExistingTeams();
                LoadAvailablePlayers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== ADD PLAYER TO TEAM ====================
        private void btnAddPlayer_Click(object sender, EventArgs e)
        {
            if (lstAvailablePlayers.SelectedItem == null)
            {
                MessageBox.Show("Please select a player!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var player = (PlayerItem)lstAvailablePlayers.SelectedItem;
            lstSelectedPlayers.Items.Add(player);
            lstAvailablePlayers.Items.Remove(player);

            lblSelected.Text = $"Selected Players: {lstSelectedPlayers.Items.Count}";
            lblAvailable.Text = $"Available Players: {lstAvailablePlayers.Items.Count}";
        }

        // ==================== REMOVE PLAYER FROM TEAM ====================
        private void btnRemovePlayer_Click(object sender, EventArgs e)
        {
            if (lstSelectedPlayers.SelectedItem == null)
            {
                MessageBox.Show("Please select a player to remove!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var player = (PlayerItem)lstSelectedPlayers.SelectedItem;
            lstAvailablePlayers.Items.Add(player);
            lstSelectedPlayers.Items.Remove(player);

            lblSelected.Text = $"Selected Players: {lstSelectedPlayers.Items.Count}";
            lblAvailable.Text = $"Available Players: {lstAvailablePlayers.Items.Count}";
        }

        // ==================== EDIT TEAM ====================
        private void btnEditTeam_Click(object sender, EventArgs e)
        {
            if (dgvTeams.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a team to edit!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int teamID = Convert.ToInt32(dgvTeams.SelectedRows[0].Cells["TeamID"].Value);

            // Load team data
            string query = "SELECT * FROM Teams WHERE TeamID = @TeamID";
            DataTable dt = db.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@TeamID", teamID)
            });

            if (dt.Rows.Count > 0)
            {
                txtTeamName.Text = dt.Rows[0]["TeamName"].ToString();
                txtCaptain.Text = dt.Rows[0]["TeamCaptain"]?.ToString() ?? "";

                // Select event
                int eventID = Convert.ToInt32(dt.Rows[0]["EventID"]);
                for (int i = 0; i < cmbEvent.Items.Count; i++)
                {
                    DataRowView drv = cmbEvent.Items[i] as DataRowView;
                    if (drv != null && Convert.ToInt32(drv["EventID"]) == eventID)
                    {
                        cmbEvent.SelectedIndex = i;
                        break;
                    }
                }

                // Load team members
                LoadTeamMembers(teamID);

                btnSaveTeam.Visible = false;
                btnUpdateTeam.Visible = true;
                btnCancelEdit.Visible = true;
            }
        }

        // ==================== LOAD TEAM MEMBERS ====================
        private void LoadTeamMembers(int teamID)
        {
            lstSelectedPlayers.Items.Clear();

            string query = @"
                SELECT ep.EPID, p.StudentID + ' - ' + p.FullName AS Display
                FROM EventParticipants ep
                JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                WHERE ep.TeamID = @TeamID";

            DataTable dt = db.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@TeamID", teamID)
            });

            foreach (DataRow row in dt.Rows)
            {
                lstSelectedPlayers.Items.Add(new PlayerItem(
                    Convert.ToInt32(row["EPID"]),
                    row["Display"].ToString()
                ));
            }

            lblSelected.Text = $"Selected Players: {lstSelectedPlayers.Items.Count}";
        }

        // ==================== UPDATE TEAM ====================
        private void btnUpdateTeam_Click(object sender, EventArgs e)
        {
            if (dgvTeams.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a team first!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int teamID = Convert.ToInt32(dgvTeams.SelectedRows[0].Cells["TeamID"].Value);
            string teamName = txtTeamName.Text.Trim();
            string captain = txtCaptain.Text.Trim();

            if (string.IsNullOrWhiteSpace(teamName))
            {
                MessageBox.Show("Please enter a team name!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Update team info
            string updateTeamQuery = @"
                UPDATE Teams 
                SET TeamName = @Name, TeamCaptain = @Captain, EventID = @EventID
                WHERE TeamID = @TeamID";

            SqlParameter[] teamParams = {
                new SqlParameter("@Name", teamName),
                new SqlParameter("@Captain", string.IsNullOrEmpty(captain) ? (object)DBNull.Value : captain),
                new SqlParameter("@EventID", selectedEventID),
                new SqlParameter("@TeamID", teamID)
            };

            db.ExecuteNonQuery(updateTeamQuery, teamParams);

            // Update team members - clear old ones first
            string clearQuery = "UPDATE EventParticipants SET TeamID = NULL WHERE TeamID = @TeamID";
            db.ExecuteNonQuery(clearQuery, new SqlParameter[] { new SqlParameter("@TeamID", teamID) });

            // Add selected players
            foreach (PlayerItem player in lstSelectedPlayers.Items)
            {
                string addQuery = "UPDATE EventParticipants SET TeamID = @TeamID WHERE EPID = @EPID";
                db.ExecuteNonQuery(addQuery, new SqlParameter[] {
                    new SqlParameter("@TeamID", teamID),
                    new SqlParameter("@EPID", player.ID)
                });
            }

            MessageBox.Show("Team updated successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearFields();
            LoadExistingTeams();
            LoadAvailablePlayers();
        }

        // ==================== DELETE TEAM ====================
        private void btnDeleteTeam_Click(object sender, EventArgs e)
        {
            if (dgvTeams.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a team to delete!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int teamID = Convert.ToInt32(dgvTeams.SelectedRows[0].Cells["TeamID"].Value);
            string teamName = dgvTeams.SelectedRows[0].Cells["TeamName"].Value.ToString();

            if (MessageBox.Show($"Delete team '{teamName}'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Remove players from team first
                string updateQuery = "UPDATE EventParticipants SET TeamID = NULL WHERE TeamID = @TeamID";
                db.ExecuteNonQuery(updateQuery, new SqlParameter[] {
                    new SqlParameter("@TeamID", teamID)
                });

                // Delete team
                string deleteQuery = "DELETE FROM Teams WHERE TeamID = @TeamID";
                db.ExecuteNonQuery(deleteQuery, new SqlParameter[] {
                    new SqlParameter("@TeamID", teamID)
                });

                MessageBox.Show("Team deleted!", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadExistingTeams();
                LoadAvailablePlayers();
            }
        }

        // ==================== CLEAR FIELDS ====================
        private void ClearFields()
        {
            txtTeamName.Clear();
            txtCaptain.Clear();
            txtSearch.Clear();
            lstSelectedPlayers.Items.Clear();
            lblSelected.Text = "Selected Players: 0";
            btnSaveTeam.Visible = true;
            btnUpdateTeam.Visible = false;
            btnCancelEdit.Visible = false;
        }

        private void btnCancelEdit_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // ==================== FORMAT GRID ====================
        private void FormatTeamGrid()
        {
            dgvTeams.ScrollBars = ScrollBars.Both;
            dgvTeams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (dgvTeams.Columns["TeamID"] != null) dgvTeams.Columns["TeamID"].Visible = false;
            if (dgvTeams.Columns["TeamName"] != null) dgvTeams.Columns["TeamName"].HeaderText = "Team Name";
            if (dgvTeams.Columns["TeamCaptain"] != null) dgvTeams.Columns["TeamCaptain"].HeaderText = "Captain";
            if (dgvTeams.Columns["EventName"] != null) dgvTeams.Columns["EventName"].HeaderText = "Event";
            if (dgvTeams.Columns["Members"] != null) dgvTeams.Columns["Members"].HeaderText = "Players";
            if (dgvTeams.Columns["CreatedDate"] != null) dgvTeams.Columns["CreatedDate"].HeaderText = "Created";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadExistingTeams();
            LoadAvailablePlayers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // ==================== HELPER CLASS ====================
    public class PlayerItem
    {
        public int ID { get; set; }
        public string Text { get; set; }

        public PlayerItem(int id, string text)
        {
            ID = id;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}