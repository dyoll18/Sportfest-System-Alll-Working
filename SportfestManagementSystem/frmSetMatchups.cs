using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SportfestManagementSystem
{
    public partial class frmSetMatchups : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private int selectedEventID = -1;

        public frmSetMatchups()
        {
            InitializeComponent();
        }

        private void frmSetMatchups_Load(object sender, EventArgs e)
        {
            LoadEvents();
            ClearOpponents();
            btnSetMatch.Enabled = false;
        }

        // ==================== LOAD EVENTS ====================
        private void LoadEvents()
        {
            try
            {
                string query = "SELECT EventID, EventName FROM SportsEvents WHERE Status IN ('Upcoming', 'Ongoing') ORDER BY EventName";
                DataTable dt = db.ExecuteQuery(query);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No upcoming or ongoing events found!", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                cmbEvent.DataSource = dt;
                cmbEvent.DisplayMember = "EventName";
                cmbEvent.ValueMember = "EventID";
                cmbEvent.SelectedIndex = -1;
                cmbEvent.Text = "-- Select Event --";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading events: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== EVENT SELECTED ====================
        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null) return;
            if (!(cmbEvent.SelectedValue is int)) return;

            selectedEventID = Convert.ToInt32(cmbEvent.SelectedValue);
            LoadParticipants();
            LoadExistingMatchups();
        }

        // ==================== LOAD PARTICIPANTS ====================
        private void LoadParticipants()
        {
            lstAvailable.Items.Clear();

            if (selectedEventID == -1) return;

            try
            {
                // Simple query - get all participants for this event
                // Use LEFT JOIN in case Participants table has missing records
                string query = @"
                    SELECT 
                        ep.EPID,
                        ISNULL(p.StudentID, 'NO-ID') + ' - ' + ISNULL(p.FullName, 'Unknown') + 
                        CASE WHEN ep.TeamName IS NOT NULL AND ep.TeamName <> '' 
                             THEN ' [' + ep.TeamName + ']' 
                             ELSE '' END AS Display
                    FROM EventParticipants ep
                    LEFT JOIN Participants p ON ep.ParticipantID = p.ParticipantID
                    WHERE ep.EventID = @EventID
                    ORDER BY ISNULL(p.FullName, 'Unknown')";

                SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
                DataTable dt = db.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No participants registered for this event!", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    lstAvailable.Items.Add(new ListItem(
                        Convert.ToInt32(row["EPID"]),
                        row["Display"].ToString()
                    ));
                }

                lblAvailable.Text = $"Available: {lstAvailable.Items.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading participants: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== LOAD EXISTING MATCHUPS ====================
        private void LoadExistingMatchups()
        {
            dgvMatchups.DataSource = null;

            if (selectedEventID == -1) return;

            try
            {
                string query = @"
                    SELECT 
                        m.MatchupID,
                        ISNULL(p1.FullName, 'Player 1') AS 'Player/Team 1',
                        ISNULL(p2.FullName, 'TBD') AS 'Player/Team 2',
                        m.Round,
                        ISNULL(p3.FullName, 'Not Decided') AS 'Winner'
                    FROM Matchups m
                    LEFT JOIN EventParticipants ep1 ON m.Participant1ID = ep1.EPID
                    LEFT JOIN Participants p1 ON ep1.ParticipantID = p1.ParticipantID
                    LEFT JOIN EventParticipants ep2 ON m.Participant2ID = ep2.EPID
                    LEFT JOIN Participants p2 ON ep2.ParticipantID = p2.ParticipantID
                    LEFT JOIN EventParticipants ep3 ON m.WinnerID = ep3.EPID
                    LEFT JOIN Participants p3 ON ep3.ParticipantID = p3.ParticipantID
                    WHERE m.EventID = @EventID
                    ORDER BY m.MatchupID";

                SqlParameter[] parameters = { new SqlParameter("@EventID", selectedEventID) };
                DataTable dt = db.ExecuteQuery(query, parameters);
                dgvMatchups.DataSource = dt;

                FormatMatchupGrid();
            }
            catch (Exception ex)
            {
                // Matchups table might not exist yet - just show empty
                MessageBox.Show("Note: " + ex.Message, "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // ==================== ADD TO OPPONENT 1 ====================
        private void btnAddOpp1_Click(object sender, EventArgs e)
        {
            if (lstAvailable.SelectedItem == null)
            {
                MessageBox.Show("Please select a participant from Available list!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (lstOpponent1.Items.Count > 0)
            {
                MessageBox.Show("Opponent 1 already selected! Remove first.", "Full",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = (ListItem)lstAvailable.SelectedItem;
            lstOpponent1.Items.Add(item);
            lstAvailable.Items.Remove(item);
            CheckCanMatch();
        }

        // ==================== ADD TO OPPONENT 2 ====================
        private void btnAddOpp2_Click(object sender, EventArgs e)
        {
            if (lstAvailable.SelectedItem == null)
            {
                MessageBox.Show("Please select a participant from Available list!", "Select",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (lstOpponent2.Items.Count > 0)
            {
                MessageBox.Show("Opponent 2 already selected! Remove first.", "Full",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = (ListItem)lstAvailable.SelectedItem;
            lstOpponent2.Items.Add(item);
            lstAvailable.Items.Remove(item);
            CheckCanMatch();
        }

        // ==================== REMOVE FROM OPPONENT 1 ====================
        private void btnRemoveOpp1_Click(object sender, EventArgs e)
        {
            if (lstOpponent1.SelectedItem == null) return;

            var item = (ListItem)lstOpponent1.SelectedItem;
            lstAvailable.Items.Add(item);
            lstOpponent1.Items.Remove(item);
            CheckCanMatch();
        }

        // ==================== REMOVE FROM OPPONENT 2 ====================
        private void btnRemoveOpp2_Click(object sender, EventArgs e)
        {
            if (lstOpponent2.SelectedItem == null) return;

            var item = (ListItem)lstOpponent2.SelectedItem;
            lstAvailable.Items.Add(item);
            lstOpponent2.Items.Remove(item);
            CheckCanMatch();
        }

        // ==================== CHECK IF CAN CREATE MATCH ====================
        private void CheckCanMatch()
        {
            btnSetMatch.Enabled = lstOpponent1.Items.Count > 0 && lstOpponent2.Items.Count > 0;
            lblAvailable.Text = $"Available: {lstAvailable.Items.Count}";
        }

        // ==================== CREATE MATCHUP ====================
        private void btnSetMatch_Click(object sender, EventArgs e)
        {
            if (lstOpponent1.Items.Count == 0 || lstOpponent2.Items.Count == 0) return;

            var opp1 = (ListItem)lstOpponent1.Items[0];
            var opp2 = (ListItem)lstOpponent2.Items[0];

            string round = txtRound.Text.Trim();
            if (string.IsNullOrEmpty(round)) round = "Round 1";

            try
            {
                string query = @"
                    INSERT INTO Matchups (EventID, Participant1ID, Participant2ID, Round, MatchDate)
                    VALUES (@EventID, @P1, @P2, @Round, GETDATE())";

                SqlParameter[] parameters = {
                    new SqlParameter("@EventID", selectedEventID),
                    new SqlParameter("@P1", opp1.ID),      // EPID
                    new SqlParameter("@P2", opp2.ID),      // EPID
                    new SqlParameter("@Round", round)
                };

                int result = db.ExecuteNonQuery(query, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Matchup created successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearOpponents();
                    LoadParticipants();      // Refresh available list
                    LoadExistingMatchups();  // Refresh grid
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating matchup: " + ex.Message, "Error",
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
                try
                {
                    string query = "DELETE FROM Matchups WHERE MatchupID = @MatchupID";
                    db.ExecuteNonQuery(query, new SqlParameter[] {
                        new SqlParameter("@MatchupID", matchupID)
                    });

                    LoadParticipants();
                    LoadExistingMatchups();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== CLEAR OPPONENTS ====================
        private void ClearOpponents()
        {
            lstOpponent1.Items.Clear();
            lstOpponent2.Items.Clear();
            txtRound.Text = "Round 1";
            btnSetMatch.Enabled = false;
        }

        // ==================== FORMAT GRID ====================
        private void FormatMatchupGrid()
        {
            if (dgvMatchups.Columns["MatchupID"] != null)
                dgvMatchups.Columns["MatchupID"].Visible = false;

            dgvMatchups.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMatchups.ScrollBars = ScrollBars.Both;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {

        }
    }

    // ==================== HELPER CLASS ====================
    public class ListItem
    {
        public int ID { get; set; }
        public string Text { get; set; }

        public ListItem(int id, string text)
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