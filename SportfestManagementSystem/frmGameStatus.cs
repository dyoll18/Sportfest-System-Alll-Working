using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmGameStatus : Form
    {
        DatabaseConnection db = new DatabaseConnection();

        public frmGameStatus()
        {
            InitializeComponent();
        }

        private void frmEventStatus_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.AddRange(new string[] { "All", "Upcoming", "Ongoing", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;
            LoadEvents("All");
        }

        private void LoadEvents(string status)
        {
            string query;
            SqlParameter[] parameters = null;

            if (status == "All")
            {
                query = @"SELECT EventID, EventName, EventCategory, EventDate, 
                         Venue, Description, Status
                         FROM SportsEvents 
                         ORDER BY 
                            CASE Status 
                                WHEN 'Ongoing' THEN 1
                                WHEN 'Upcoming' THEN 2
                                WHEN 'Completed' THEN 3
                                WHEN 'Cancelled' THEN 4
                                ELSE 5
                            END, EventDate";
            }
            else
            {
                query = @"SELECT EventID, EventName, EventCategory, EventDate, 
                         Venue, Description, Status
                         FROM SportsEvents 
                         WHERE Status = @Status
                         ORDER BY EventDate";
                parameters = new SqlParameter[] { new SqlParameter("@Status", status) };
            }

            DataTable dt = db.ExecuteQuery(query, parameters);
            dgvEvents.DataSource = dt;

            FormatColumns();
            ColorRows();
        }

        private void FormatColumns()
        {
            dgvEvents.ScrollBars = ScrollBars.Both;
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            if (dgvEvents.Columns["EventID"] != null) dgvEvents.Columns["EventID"].HeaderText = "ID";
            if (dgvEvents.Columns["EventName"] != null) dgvEvents.Columns["EventName"].HeaderText = "Event Name";
            if (dgvEvents.Columns["EventCategory"] != null) dgvEvents.Columns["EventCategory"].HeaderText = "Category";
            if (dgvEvents.Columns["EventDate"] != null) dgvEvents.Columns["EventDate"].HeaderText = "Date";
            if (dgvEvents.Columns["Venue"] != null) dgvEvents.Columns["Venue"].HeaderText = "Venue";
            if (dgvEvents.Columns["Description"] != null) dgvEvents.Columns["Description"].HeaderText = "Description";
            if (dgvEvents.Columns["Status"] != null) dgvEvents.Columns["Status"].HeaderText = "Status";
        }

        private void ColorRows()
        {
            foreach (DataGridViewRow row in dgvEvents.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                switch (status)
                {
                    case "Ongoing":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightGreen;
                        break;
                    case "Upcoming":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                        break;
                    case "Completed":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
                        break;
                    case "Cancelled":
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        break;
                }
            }
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEvents(cmbStatus.SelectedItem.ToString());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEvents(cmbStatus.SelectedItem.ToString());
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}