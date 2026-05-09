using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmMedalists : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmMedalists()
        {
            InitializeComponent();
        }

        private void frmMedalists_Load(object sender, EventArgs e)
        {
            LoadCompletedEvents();
        }

        private void LoadCompletedEvents()
        {
            string query = "SELECT EventID, EventName FROM SportsEvents WHERE Status = 'Completed' ORDER BY EventName";
            DataTable dt = db.ExecuteQuery(query);

            DataRow allRow = dt.NewRow();
            allRow["EventID"] = 0;
            allRow["EventName"] = "All Events";
            dt.Rows.InsertAt(allRow, 0);

            cmbEvent.DataSource = dt;
            cmbEvent.DisplayMember = "EventName";
            cmbEvent.ValueMember = "EventID";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (cmbEvent.SelectedValue == null) return;

            int eventID = Convert.ToInt32(cmbEvent.SelectedValue);
            LoadMedalists(eventID);
        }

        private void LoadMedalists(int eventID)
        {
            string query;
            SqlParameter[] parameters = null;

            if (eventID == 0) // All events
            {
                query = @"
                    SELECT 
                        se.EventName AS 'Event',
                        se.EventCategory AS 'Category',
                        er.EntryType AS 'Type',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN t.TeamName
                            ELSE p.StudentID
                        END AS 'ID_Number',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN t.TeamName
                            ELSE p.FullName
                        END AS 'Winner Name',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN 'TEAM'
                            ELSE p.Course
                        END AS 'Course',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN ''
                            ELSE p.YearLevel
                        END AS 'YearLevel',
                        er.Score,
                        er.Ranking,
                        CASE 
                            WHEN er.Ranking = 1 THEN '🥇 GOLD'
                            WHEN er.Ranking = 2 THEN '🥈 SILVER'
                            WHEN er.Ranking = 3 THEN '🥉 BRONZE'
                            ELSE CONCAT('Rank ', er.Ranking)
                        END AS 'Medal',
                        er.Remarks
                    FROM EventResults er
                    JOIN SportsEvents se ON er.EventID = se.EventID
                    LEFT JOIN Participants p ON er.ParticipantID = p.ParticipantID AND er.EntryType = 'PLAYER'
                    LEFT JOIN Teams t ON er.ParticipantID = t.TeamID AND er.EntryType = 'TEAM'
                    WHERE er.Ranking <= 3
                    ORDER BY se.EventName, er.Ranking";
            }
            else
            {
                query = @"
                    SELECT 
                        se.EventName AS 'Event',
                        se.EventCategory AS 'Category',
                        er.EntryType AS 'Type',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN t.TeamName
                            ELSE p.StudentID
                        END AS 'ID_Number',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN t.TeamName
                            ELSE p.FullName
                        END AS 'Winner Name',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN 'TEAM'
                            ELSE p.Course
                        END AS 'Course',
                        CASE 
                            WHEN er.EntryType = 'TEAM' THEN ''
                            ELSE p.YearLevel
                        END AS 'YearLevel',
                        er.Score,
                        er.Ranking,
                        CASE 
                            WHEN er.Ranking = 1 THEN '🥇 GOLD'
                            WHEN er.Ranking = 2 THEN '🥈 SILVER'
                            WHEN er.Ranking = 3 THEN '🥉 BRONZE'
                        END AS 'Medal',
                        er.Remarks
                    FROM EventResults er
                    JOIN SportsEvents se ON er.EventID = se.EventID
                    LEFT JOIN Participants p ON er.ParticipantID = p.ParticipantID AND er.EntryType = 'PLAYER'
                    LEFT JOIN Teams t ON er.ParticipantID = t.TeamID AND er.EntryType = 'TEAM'
                    WHERE er.EventID = @EventID AND er.Ranking <= 3
                    ORDER BY er.Ranking";

                parameters = new SqlParameter[] { new SqlParameter("@EventID", eventID) };
            }

            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvMedalists.DataSource = dt;

            FormatColumns();
            ColorMedalRows();
            UpdateStats(dt);
        }

        private void FormatColumns()
        {
            dgvMedalists.ScrollBars = ScrollBars.Both;
            dgvMedalists.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (dgvMedalists.Columns["Event"] != null) dgvMedalists.Columns["Event"].HeaderText = "Event";
            if (dgvMedalists.Columns["Category"] != null) dgvMedalists.Columns["Category"].HeaderText = "Category";
            if (dgvMedalists.Columns["Type"] != null) dgvMedalists.Columns["Type"].HeaderText = "Type";
            if (dgvMedalists.Columns["ID_Number"] != null) dgvMedalists.Columns["ID_Number"].HeaderText = "ID / Team";
            if (dgvMedalists.Columns["Winner Name"] != null) dgvMedalists.Columns["Winner Name"].HeaderText = "Winner";
            if (dgvMedalists.Columns["Course"] != null) dgvMedalists.Columns["Course"].HeaderText = "Course / Team";
            if (dgvMedalists.Columns["YearLevel"] != null) dgvMedalists.Columns["YearLevel"].HeaderText = "Year";
            if (dgvMedalists.Columns["Score"] != null) dgvMedalists.Columns["Score"].HeaderText = "Score";
            if (dgvMedalists.Columns["Ranking"] != null) dgvMedalists.Columns["Ranking"].HeaderText = "Rank";
            if (dgvMedalists.Columns["Medal"] != null) dgvMedalists.Columns["Medal"].HeaderText = "Medal";
            if (dgvMedalists.Columns["Remarks"] != null) dgvMedalists.Columns["Remarks"].HeaderText = "Remarks";
        }

        private void ColorMedalRows()
        {
            foreach (DataGridViewRow row in dgvMedalists.Rows)
            {
                string medal = row.Cells["Medal"].Value?.ToString() ?? "";
                string type = row.Cells["Type"].Value?.ToString() ?? "";

                if (medal.Contains("GOLD"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Gold;
                else if (medal.Contains("SILVER"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.Silver;
                else if (medal.Contains("BRONZE"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(205, 127, 50);

                // Make team rows bold
                if (type == "TEAM")
                    row.DefaultCellStyle.Font = new System.Drawing.Font(dgvMedalists.Font, System.Drawing.FontStyle.Bold);
            }
        }

        private void UpdateStats(DataTable dt)
        {
            int gold = 0, silver = 0, bronze = 0;
            int teamGold = 0, teamSilver = 0, teamBronze = 0;
            int playerGold = 0, playerSilver = 0, playerBronze = 0;

            foreach (DataRow row in dt.Rows)
            {
                int rank = Convert.ToInt32(row["Ranking"]);
                string type = row["Type"].ToString();

                if (rank == 1)
                {
                    gold++;
                    if (type == "TEAM") teamGold++; else playerGold++;
                }
                else if (rank == 2)
                {
                    silver++;
                    if (type == "TEAM") teamSilver++; else playerSilver++;
                }
                else if (rank == 3)
                {
                    bronze++;
                    if (type == "TEAM") teamBronze++; else playerBronze++;
                }
            }

            lblGold.Text = $"🥇 Gold: {gold} (Teams: {teamGold}, Players: {playerGold})";
            lblSilver.Text = $"🥈 Silver: {silver} (Teams: {teamSilver}, Players: {playerSilver})";
            lblBronze.Text = $"🥉 Bronze: {bronze} (Teams: {teamBronze}, Players: {playerBronze})";
            lblTotal.Text = $"Total Medalists: {dt.Rows.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCompletedEvents();
            btnLoad_Click(sender, e);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}