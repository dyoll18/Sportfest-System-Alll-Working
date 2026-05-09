using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmAwardMedals : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int selectedEventID = -1;
        private bool isTeamSport = false;

        // Team sports list
        private readonly string[] teamSports = { "Basketball", "Volleyball", "Football", "Esports" };

        public frmAwardMedals()
        {
            InitializeComponent();
        }

        private void frmAwardMedals_Load(object sender, EventArgs e)
        {
            LoadCompletedEvents();
            SetupRankingCombo();
        }

        // ==================== LOAD COMPLETED EVENTS ====================
        private void LoadCompletedEvents()
        {
            string query = "SELECT EventID, EventName, EventCategory FROM SportsEvents WHERE Status = 'Completed' ORDER BY EventName";
            DataTable dt = db.ExecuteQuery(query);
            cmbEvent.DataSource = dt;
            cmbEvent.DisplayMember = "EventName";
            cmbEvent.ValueMember = "EventID";
            cmbEvent.SelectedIndex = -1;
        }

        // ==================== SETUP RANKING COMBO ====================
        private void SetupRankingCombo()
        {
            cmbRanking.Items.Clear();
            cmbRanking.Items.Add(new RankingItem(1, "🥇 GOLD (1st Place)"));
            cmbRanking.Items.Add(new RankingItem(2, "🥈 SILVER (2nd Place)"));
            cmbRanking.Items.Add(new RankingItem(3, "🥉 BRONZE (3rd Place)"));
            cmbRanking.Items.Add(new RankingItem(4, "4th Place"));
            cmbRanking.Items.Add(new RankingItem(5, "5th Place"));
            cmbRanking.DisplayMember = "Text";
            cmbRanking.ValueMember = "Rank";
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

            // Check if team sport
            string category = GetEventCategory(selectedEventID);
            isTeamSport = IsTeamSport(category);

            // Update label
            lblParticipant.Text = isTeamSport ? "Team:" : "Participant:";

            LoadParticipants();
            LoadExistingAwards();
        }

        // ==================== GET EVENT CATEGORY ====================
        private string GetEventCategory(int eventID)
        {
            string query = "SELECT EventCategory FROM SportsEvents WHERE EventID = @EventID";
            SqlParameter[] parameters = { new SqlParameter("@EventID", eventID) };
            DataTable dt = db.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
                return dt.Rows[0]["EventCategory"].ToString();

            return "";
        }

        // ==================== CHECK IF TEAM SPORT ====================
        private bool IsTeamSport(string category)
        {
            foreach (string sport in teamSports)
            {
                if (sport.Equals(category, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // ==================== LOAD PARTICIPANTS (TEAMS OR PLAYERS) ====================
        private void LoadParticipants()
        {
            cmbParticipant.Items.Clear();

            if (selectedEventID == -1) return;

            try
            {
                if (isTeamSport)
                {
                    // Show TEAMS for team sports
                    string query = @"
                        SELECT 
                            t.TeamID,
                            t.TeamName AS Display,
                            'TEAM' AS Type
                        FROM Teams t
                        WHERE t.EventID = @EventID
                        AND t.IsActive = 1
                        AND t.TeamID NOT IN (
                            SELECT ParticipantID FROM EventResults 
                            WHERE EventID = @EventID
                        )
                        ORDER BY t.TeamName";

                    SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
                    DataTable dt = db.ExecuteQuery(query, parameters);

                    foreach (DataRow row in dt.Rows)
                    {
                        cmbParticipant.Items.Add(new ParticipantItem(
                            Convert.ToInt32(row["TeamID"]),
                            0,  // No ParticipantID for teams
                            row["Display"].ToString(),
                            row["Display"].ToString(),
                            "TEAM"
                        ));
                    }
                }
                else
                {
                    // Show INDIVIDUAL PLAYERS for individual sports
                    string query = @"
                        SELECT 
                            ep.EPID,
                            ep.ParticipantID,
                            p.StudentID + ' - ' + p.FullName + 
                            CASE WHEN ep.TeamName IS NOT NULL AND ep.TeamName <> '' 
                                 THEN ' [' + ep.TeamName + ']' ELSE '' END AS Display,
                            p.FullName
                        FROM EventParticipants ep
                        JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                        WHERE ep.EventID = @EventID
                        AND ep.EPID NOT IN (
                            SELECT ParticipantID FROM EventResults 
                            WHERE EventID = @EventID
                        )
                        ORDER BY p.FullName";

                    SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
                    DataTable dt = db.ExecuteQuery(query, parameters);

                    foreach (DataRow row in dt.Rows)
                    {
                        cmbParticipant.Items.Add(new ParticipantItem(
                            Convert.ToInt32(row["EPID"]),
                            Convert.ToInt32(row["ParticipantID"]),
                            row["Display"].ToString(),
                            row["FullName"].ToString(),
                            "PLAYER"
                        ));
                    }
                }

                cmbParticipant.DisplayMember = "Text";
                cmbParticipant.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participants: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== LOAD EXISTING AWARDS ====================
        private void LoadExistingAwards()
        {
            string query;

            if (isTeamSport)
            {
                // Show TEAM awards
                query = @"
            SELECT 
                er.ResultID,
                'TEAM' AS 'Type',
                t.TeamName AS 'Name',
                '' AS 'Course',
                '' AS 'YearLevel',
                er.Score,
                er.Ranking,
                CASE 
                    WHEN er.Ranking = 1 THEN '🥇 GOLD'
                    WHEN er.Ranking = 2 THEN '🥈 SILVER'
                    WHEN er.Ranking = 3 THEN '🥉 BRONZE'
                    ELSE 'Rank ' + CAST(er.Ranking AS NVARCHAR)
                END AS 'Medal',
                er.Remarks
            FROM EventResults er
            JOIN Teams t ON er.ParticipantID = t.TeamID
            WHERE er.EventID = @EventID AND er.EntryType = 'TEAM'
            ORDER BY er.Ranking";
            }
            else
            {
                // Show INDIVIDUAL awards
                query = @"
            SELECT 
                er.ResultID,
                'PLAYER' AS 'Type',
                p.FullName AS 'Name',
                p.Course,
                p.YearLevel,
                er.Score,
                er.Ranking,
                CASE 
                    WHEN er.Ranking = 1 THEN '🥇 GOLD'
                    WHEN er.Ranking = 2 THEN '🥈 SILVER'
                    WHEN er.Ranking = 3 THEN '🥉 BRONZE'
                    ELSE 'Rank ' + CAST(er.Ranking AS NVARCHAR)
                END AS 'Medal',
                er.Remarks
            FROM EventResults er
            JOIN Participants p ON er.ParticipantID = p.ParticipantID
            WHERE er.EventID = @EventID AND er.EntryType = 'PLAYER'
            ORDER BY er.Ranking";
            }

            SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvAwards.DataSource = dt;

            FormatGrid();
            ColorRows();
        }

        // ==================== AWARD MEDAL ====================
        private void btnAward_Click(object sender, EventArgs e)
        {
            if (cmbParticipant.SelectedItem == null)
            {
                MessageBox.Show("Please select a " + (isTeamSport ? "team" : "participant") + "!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRanking.SelectedItem == null)
            {
                MessageBox.Show("Please select a medal/ranking!", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var participant = (ParticipantItem)cmbParticipant.SelectedItem;
            var ranking = (RankingItem)cmbRanking.SelectedItem;
            string score = txtScore.Text.Trim();
            string remarks = ranking.Rank <= 3 ? ranking.Text.Split(' ')[1] + " Medal" : "";

            // Check if rank is taken
            string checkQuery = "SELECT COUNT(*) FROM EventResults WHERE EventID = @EventID AND Ranking = @Ranking";
            SqlParameter[] checkParams = {
        new SqlParameter("@EventID", selectedEventID),
        new SqlParameter("@Ranking", ranking.Rank)
    };
            int exists = Convert.ToInt32(db.ExecuteQuery(checkQuery, checkParams).Rows[0][0]);

            if (exists > 0)
            {
                DialogResult overwrite = MessageBox.Show(
                    $"Rank {ranking.Rank} is already awarded!\n\nOverwrite?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (overwrite == DialogResult.No) return;

                string delQuery = "DELETE FROM EventResults WHERE EventID = @EventID AND Ranking = @Ranking";
                db.ExecuteNonQuery(delQuery, checkParams);
            }

            // Use appropriate ID and EntryType
            int participantID = isTeamSport ? participant.ID : participant.ParticipantID;
            string entryType = isTeamSport ? "TEAM" : "PLAYER";

            string query = @"
        INSERT INTO EventResults (EventID, ParticipantID, Score, Ranking, Remarks, RecordedDate, EntryType)
        VALUES (@EventID, @ParticipantID, @Score, @Ranking, @Remarks, GETDATE(), @EntryType)";

            SqlParameter[] parameters = {
        new SqlParameter("@EventID", selectedEventID),
        new SqlParameter("@ParticipantID", participantID),
        new SqlParameter("@Score", string.IsNullOrEmpty(score) ? (object)DBNull.Value : score),
        new SqlParameter("@Ranking", ranking.Rank),
        new SqlParameter("@Remarks", remarks),
        new SqlParameter("@EntryType", entryType)
    };

            try
            {
                int result = db.ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    string type = isTeamSport ? "Team" : "Participant";
                    MessageBox.Show($"{ranking.Text} awarded to {participant.Name}!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtScore.Clear();
                    cmbParticipant.SelectedIndex = -1;
                    cmbRanking.SelectedIndex = -1;

                    LoadParticipants();
                    LoadExistingAwards();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== DELETE AWARD ====================
        private void btnDeleteAward_Click(object sender, EventArgs e)
        {
            if (dgvAwards.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an award to remove!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int resultID = Convert.ToInt32(dgvAwards.SelectedRows[0].Cells["ResultID"].Value);
            string name = dgvAwards.SelectedRows[0].Cells["Name"].Value.ToString();

            if (MessageBox.Show($"Remove award from {name}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string query = "DELETE FROM EventResults WHERE ResultID = @ResultID";
                db.ExecuteNonQuery(query, new SqlParameter[] {
                    new SqlParameter("@ResultID", resultID)
                });

                LoadParticipants();
                LoadExistingAwards();
            }
        }

        // ==================== FORMAT GRID ====================
        private void FormatGrid()
        {
            dgvAwards.ScrollBars = ScrollBars.Both;
            dgvAwards.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            if (dgvAwards.Columns["ResultID"] != null) dgvAwards.Columns["ResultID"].Visible = false;
            if (dgvAwards.Columns["Type"] != null) dgvAwards.Columns["Type"].Visible = false;
        }

        // ==================== COLOR MEDAL ROWS ====================
        private void ColorRows()
        {
            foreach (DataGridViewRow row in dgvAwards.Rows)
            {
                string medal = row.Cells["Medal"].Value?.ToString() ?? "";
                if (medal.Contains("GOLD"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Gold;
                else if (medal.Contains("SILVER"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Silver;
                else if (medal.Contains("BRONZE"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(205, 127, 50);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadParticipants();
            LoadExistingAwards();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // ==================== HELPER CLASSES ====================
    public class RankingItem
    {
        public int Rank { get; set; }
        public string Text { get; set; }
        public RankingItem(int rank, string text) { Rank = rank; Text = text; }
    }

    public class ParticipantItem
    {
        public int ID { get; set; }              // EPID or TeamID
        public int ParticipantID { get; set; }   // Actual ParticipantID (for players)
        public string Text { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }       // "TEAM" or "PLAYER"

        public ParticipantItem(int id, int participantID, string text, string name, string type)
        {
            ID = id;
            ParticipantID = participantID;
            Text = text;
            Name = name;
            Type = type;
        }
    }
}