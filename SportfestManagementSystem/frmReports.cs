using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SportfestManagementSystem
{
    public partial class frmReports : Form
    {
        DatabaseConnection db = new DatabaseConnection();
        private DataTable currentReportData;
        private bool isMedalistsReport = false;

        public frmReports()
        {
            InitializeComponent();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            cmbReportType.Items.AddRange(new string[] {
                "All Participants",
                "All Games",
                "Game Registrations",
                "Game Results",
                "Players by Course",
                "Players by Year Level",
                "Medalists Report"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private void btnGenerate_Click_2(object sender, EventArgs e)
        {
            string query = "";
            string title = "";
            string subtitle = "";
            isMedalistsReport = false;

            switch (cmbReportType.SelectedIndex)
            {
                case 0:
                    query = @"SELECT StudentID, FullName, Course, YearLevel, Gender, ContactNumber, Email, DateRegistered FROM Participants ORDER BY FullName";
                    title = "PARTICIPANTS MASTER LIST";
                    subtitle = "University Sportfest Participant Records";
                    break;
                case 1:
                    query = @"SELECT EventName, EventCategory, EventDate, Venue, Status FROM [SportsEvents] ORDER BY EventDate";
                    title = "EVENTS SCHEDULE";
                    subtitle = "University Sportfest Events List";
                    break;
                case 2:
                    query = @"SELECT e.EventName, p.StudentID, p.FullName, p.Course, ep.TeamName, ep.Position, ep.RegistrationDate FROM [EventParticipants] ep JOIN [SportsEvents] e ON ep.EventID = e.EventID JOIN Participants p ON ep.ParticipantID = p.ParticipantID ORDER BY e.EventName, p.FullName";
                    title = "EVENT REGISTRATIONS";
                    subtitle = "Participant Registration by Event";
                    break;
                case 3:
                    query = @"SELECT e.EventName, p.StudentID, p.FullName, p.Course, r.Score, r.Ranking, r.Remarks, r.RecordedDate FROM [EventResults] r JOIN [SportsEvents] e ON r.EventID = e.EventID JOIN Participants p ON r.ParticipantID = p.ParticipantID ORDER BY e.EventName, r.Ranking";
                    title = "EVENT RESULTS";
                    subtitle = "Sportfest Competition Results";
                    break;
                case 4:
                    query = @"SELECT Course, YearLevel, COUNT(*) as TotalParticipants FROM Participants GROUP BY Course, YearLevel ORDER BY Course, YearLevel";
                    title = "PARTICIPANTS BY COURSE";
                    subtitle = "Summary Statistics";
                    break;
                case 5:
                    query = @"SELECT YearLevel, COUNT(*) as TotalParticipants, COUNT(CASE WHEN Gender = 'Male' THEN 1 END) as Male, COUNT(CASE WHEN Gender = 'Female' THEN 1 END) as Female FROM Participants GROUP BY YearLevel ORDER BY YearLevel";
                    title = "PARTICIPANTS BY YEAR LEVEL";
                    subtitle = "Gender Distribution Summary";
                    break;
                case 6:
                    isMedalistsReport = true;
                    query = @"SELECT se.EventName, se.EventCategory, er.EntryType, er.Ranking, CASE WHEN er.EntryType = 'TEAM' THEN t.TeamName ELSE p.StudentID END AS ID_Number, CASE WHEN er.EntryType = 'TEAM' THEN t.TeamName ELSE p.FullName END AS Winner, CASE WHEN er.EntryType = 'TEAM' THEN 'TEAM' ELSE p.Course END AS Course, er.Score, CASE WHEN er.Ranking = 1 THEN 'GOLD' WHEN er.Ranking = 2 THEN 'SILVER' WHEN er.Ranking = 3 THEN 'BRONZE' END AS Medal, er.Remarks FROM EventResults er JOIN SportsEvents se ON er.EventID = se.EventID LEFT JOIN Participants p ON er.ParticipantID = p.ParticipantID AND er.EntryType = 'PLAYER' LEFT JOIN Teams t ON er.ParticipantID = t.TeamID AND er.EntryType = 'TEAM' WHERE er.Ranking <= 3 ORDER BY er.Ranking, er.EntryType, se.EventName";
                    title = "MEDALISTS REPORT";
                    subtitle = "Gold, Silver, and Bronze Medalists";
                    break;
            }

            currentReportData = db.ExecuteQuery(query);
            dgvReport.DataSource = currentReportData;

            foreach (DataGridViewColumn col in dgvReport.Columns)
            {
                col.HeaderText = col.HeaderText.Replace("_", " ").ToUpper();
                
            }

            if (isMedalistsReport) ColorMedalRows();

            MessageBox.Show($"Report generated!\nTotal Records: {currentReportData.Rows.Count}", "Report Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ColorMedalRows()
        {
            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.Cells["Medal"] != null)
                {
                    string medal = row.Cells["Medal"].Value?.ToString() ?? "";
                    if (medal == "GOLD") row.DefaultCellStyle.BackColor = Color.Gold;
                    else if (medal == "SILVER") row.DefaultCellStyle.BackColor = Color.Silver;
                    else if (medal == "BRONZE") row.DefaultCellStyle.BackColor = Color.FromArgb(205, 127, 50);
                }
            }
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {
            if (currentReportData == null || currentReportData.Rows.Count == 0)
            {
                MessageBox.Show("Please generate a report first!", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string title = cmbReportType.SelectedItem.ToString().ToUpper();
            ReportGenerator report = new ReportGenerator(currentReportData, title, "University Sportfest Management System", isMedalistsReport);
            report.ShowPrintPreview();
        }

        public class ReportGenerator
        {
            private DataTable reportData;
            private string reportTitle;
            private string reportSubtitle;
            private int currentRow = 0;
            private PrintDocument printDoc;
            private bool isMedalistsReport;

            public ReportGenerator(DataTable data, string title, string subtitle = "", bool medalists = false)
            {
                reportData = data;
                reportTitle = title;
                reportSubtitle = subtitle;
                isMedalistsReport = medalists;
                printDoc = new PrintDocument();
                printDoc.PrintPage += PrintDoc_PrintPage;
            }

            public void ShowPrintPreview()
            {
                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDoc;
                preview.WindowState = FormWindowState.Maximized;
                preview.ShowDialog();
            }

            public void PrintDirectly()
            {
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDoc;
                if (printDialog.ShowDialog() == DialogResult.OK) printDoc.Print();
            }

            private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
            {
                Graphics g = e.Graphics;
                Font titleFont = new Font("Arial", 16, FontStyle.Bold);
                Font headerFont = new Font("Arial", 10, FontStyle.Bold);
                Font dataFont = new Font("Arial", 9, FontStyle.Regular);
                Font footerFont = new Font("Arial", 8, FontStyle.Italic);
                Font sectionFont = new Font("Arial", 12, FontStyle.Bold | FontStyle.Underline);
                Font subHeaderFont = new Font("Arial", 10, FontStyle.Bold | FontStyle.Italic);

                float yPos = 50;
                float leftMargin = e.MarginBounds.Left;
                float rightMargin = e.MarginBounds.Right;
                float pageWidth = e.MarginBounds.Width;

                // Header
                g.DrawString(reportTitle, titleFont, Brushes.Black, leftMargin, yPos);
                yPos += 35;
                if (!string.IsNullOrEmpty(reportSubtitle))
                {
                    g.DrawString(reportSubtitle, headerFont, Brushes.Gray, leftMargin, yPos);
                    yPos += 25;
                }
                g.DrawString("Printed on: " + DateTime.Now.ToString("MMMM dd, yyyy hh:mm tt"), footerFont, Brushes.Gray, leftMargin, yPos);
                yPos += 30;
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 20;

                if (isMedalistsReport)
                {
                    PrintMedalistsReport(g, e, ref yPos, leftMargin, rightMargin, pageWidth,
                        sectionFont, subHeaderFont, headerFont, dataFont, footerFont);
                    return;
                }

                // Standard report
                float colWidth = pageWidth / reportData.Columns.Count;
                float xPos = leftMargin;
                foreach (DataColumn col in reportData.Columns)
                {
                    if (col.ColumnName.EndsWith("ID")) continue;
                    g.DrawString(col.ColumnName, headerFont, Brushes.Black, xPos, yPos);
                    xPos += colWidth;
                }
                yPos += 25;
                g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
                yPos += 10;

                while (currentRow < reportData.Rows.Count)
                {
                    DataRow row = reportData.Rows[currentRow];
                    xPos = leftMargin;
                    foreach (DataColumn col in reportData.Columns)
                    {
                        if (col.ColumnName.EndsWith("ID")) continue;
                        string value = row[col].ToString();
                        if (value.Length > 25) value = value.Substring(0, 22) + "...";
                        g.DrawString(value, dataFont, Brushes.Black, xPos, yPos);
                        xPos += colWidth;
                    }
                    yPos += 20;
                    currentRow++;
                    if (yPos > e.MarginBounds.Bottom - 50)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                yPos = e.MarginBounds.Bottom - 30;
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 5;
                g.DrawString("--- End of Report ---", footerFont, Brushes.Gray, leftMargin + (pageWidth / 2) - 50, yPos);
                e.HasMorePages = false;
                currentRow = 0;
            }

            private void PrintMedalistsReport(Graphics g, PrintPageEventArgs e, ref float yPos,
                float leftMargin, float rightMargin, float pageWidth,
                Font sectionFont, Font subHeaderFont, Font headerFont, Font dataFont, Font footerFont)
            {
                string[] medals = { "GOLD", "SILVER", "BRONZE" };
                string[] entryTypes = { "PLAYER", "TEAM" };
                string[] typeLabels = { "Individual Sports", "Team Sports" };

                foreach (string medal in medals)
                {
                    int medalRank = medal == "GOLD" ? 1 : medal == "SILVER" ? 2 : 3;

                    // Medal Header with color
                    Brush medalBrush = Brushes.Black;
                    if (medal == "GOLD") medalBrush = Brushes.DarkGoldenrod;
                    else if (medal == "SILVER") medalBrush = Brushes.DarkSlateGray;
                    else if (medal == "BRONZE") medalBrush = Brushes.SaddleBrown;

                    g.DrawString("=== " + medal + " MEDALISTS ===", sectionFont, medalBrush, leftMargin, yPos);
                    yPos += 30;

                    for (int t = 0; t < entryTypes.Length; t++)
                    {
                        string entryType = entryTypes[t];
                        string typeLabel = typeLabels[t];

                        // Type Sub-header
                        g.DrawString(typeLabel, subHeaderFont, Brushes.DarkBlue, leftMargin + 20, yPos);
                        yPos += 22;

                        // Column headers
                        g.DrawString("Event", headerFont, Brushes.Black, leftMargin, yPos);
                        g.DrawString("Winner", headerFont, Brushes.Black, leftMargin + 200, yPos);
                        g.DrawString("Course/Team", headerFont, Brushes.Black, leftMargin + 380, yPos);
                        g.DrawString("Score", headerFont, Brushes.Black, leftMargin + 500, yPos);
                        yPos += 20;
                        g.DrawLine(Pens.Gray, leftMargin, yPos, rightMargin, yPos);
                        yPos += 8;

                        // Print rows
                        bool hasData = false;
                        while (currentRow < reportData.Rows.Count)
                        {
                            DataRow row = reportData.Rows[currentRow];
                            int rowRank = Convert.ToInt32(row["Ranking"]);
                            string rowType = row["EntryType"].ToString();

                            if (rowRank != medalRank || rowType != entryType)
                            {
                                if (rowRank > medalRank || (rowRank == medalRank && rowType != entryType && string.Compare(rowType, entryType) > 0))
                                    break;
                                currentRow++;
                                continue;
                            }

                            hasData = true;
                            g.DrawString(row["EventName"].ToString(), dataFont, Brushes.Black, leftMargin, yPos);
                            g.DrawString(row["Winner"].ToString(), dataFont, Brushes.Black, leftMargin + 200, yPos);
                            g.DrawString(row["Course"].ToString(), dataFont, Brushes.Black, leftMargin + 380, yPos);
                            g.DrawString(row["Score"].ToString(), dataFont, Brushes.Black, leftMargin + 500, yPos);
                            yPos += 18;
                            currentRow++;

                            if (yPos > e.MarginBounds.Bottom - 80)
                            {
                                e.HasMorePages = true;
                                return;
                            }
                        }

                        if (!hasData)
                        {
                            g.DrawString("No entries", dataFont, Brushes.Gray, leftMargin + 20, yPos);
                            yPos += 18;
                        }

                        yPos += 8; // Space between PLAYER and TEAM
                    }

                    // SEPARATOR LINE between medals
                    yPos += 10;
                    Pen separatorPen = new Pen(Color.Black, 2);
                    g.DrawLine(separatorPen, leftMargin, yPos, rightMargin, yPos);
                    yPos += 15;
                }

                // Footer
                yPos = e.MarginBounds.Bottom - 30;
                g.DrawLine(Pens.Black, leftMargin, yPos, rightMargin, yPos);
                yPos += 5;
                g.DrawString("--- End of Medalists Report ---", footerFont, Brushes.Gray, leftMargin + (pageWidth / 2) - 80, yPos);
                e.HasMorePages = false;
                currentRow = 0;
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e) { }
        private void btnGenerate_Click(object sender, EventArgs e) { }
        private void btnPrintPreview_Click(object sender, EventArgs e) { }
        private void btnPrint_Click(object sender, EventArgs e) { }
        private void btnGenerate_Click_1(object sender, EventArgs e) { }
        private void btnPrintPeview_Click(object sender, EventArgs e) { }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}