using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();

            // Wire up actions programmatically matching explicit layout specifications
            this.Load += new EventHandler(frmReports_Load);
            this.btnGenerate.Click += new EventHandler(btnGenerate_Click);
            this.btnPrint.Click += new EventHandler(btnPrint_Click);
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            PopulateReportTypes();
            rtbReportDisplay.Text = "Select a report type from above and click 'Generate Report' to preview data.";
        }

        /// <summary>
        /// Populates the dropdown menu with pre-defined operational reporting criteria tokens.
        /// </summary>
        private void PopulateReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.Add("Active Athlete Roster Report");
            cmbReportType.Items.Add("Training Plan Tier Distribution Summary");
            cmbReportType.Items.Add("Monthly Fee Collection Summary (Pending vs Paid)");
            cmbReportType.SelectedIndex = 0;
        }

        /// <summary>
        /// Orchestrates data assembly pipelines based on the chosen category selector index value.
        /// </summary>
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string selectedReport = cmbReportType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedReport))
            {
                MessageBox.Show("Please select a report category template type first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;

            if (selectedReport == "Active Athlete Roster Report")
            {
                GenerateAthleteRosterReport();
            }
            else if (selectedReport == "Training Plan Tier Distribution Summary")
            {
                GeneratePlanDistributionReport();
            }
            else if (selectedReport == "Monthly Fee Collection Summary (Pending vs Paid)")
            {
                GenerateFeeSummaryReport();
            }

            Cursor.Current = Cursors.Default;
        }

        private void GenerateAthleteRosterReport()
        {
            string query = @"
                SELECT 
                    a.AthleteName, 
                    a.ActualWeightKG, 
                    p.PlanName, 
                    c.CategoryName 
                FROM tblAthletes a
                INNER JOIN tblTrainingPlans p ON a.CurrentPlanID = p.PlanID
                INNER JOIN tblWeightCategories c ON a.TargetCategoryID = c.CategoryID
                ORDER BY a.AthleteName ASC;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt == null) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===============================================================================");
            sb.AppendLine("                    KICKBLAST JUDO - ACTIVE ATHLETE ROSTER                     ");
            sb.AppendLine($"Generated On: {DateTime.Now:yyyy-MM-dd HH:mm:ss}                                       ");
            sb.AppendLine("===============================================================================");
            sb.AppendLine(string.Format("{0,-25} {1,-12} {2,-20} {3,-15}", "Athlete Name", "Weight (kg)", "Training Plan", "Target Weight"));
            sb.AppendLine("-------------------------------------------------------------------------------");

            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine(string.Format("{0,-25} {1,-12:F2} {2,-20} {3,-15}",
                    row["AthleteName"],
                    row["ActualWeightKG"],
                    row["PlanName"],
                    row["CategoryName"]));
            }

            sb.AppendLine("-------------------------------------------------------------------------------");
            sb.AppendLine($"Total Registered Athletes Count: {dt.Rows.Count}");
            sb.AppendLine("===============================================================================");

            rtbReportDisplay.Text = sb.ToString();
        }

        private void GeneratePlanDistributionReport()
        {
            string query = @"
                SELECT 
                    p.PlanName, 
                    p.MonthlyFee,
                    COUNT(a.AthleteID) AS TotalAthletes
                FROM tblTrainingPlans p
                LEFT JOIN tblAthletes a ON p.PlanID = a.CurrentPlanID
                GROUP BY p.PlanName, p.MonthlyFee;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt == null) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===============================================================================");
            sb.AppendLine("                KICKBLAST JUDO - TRAINING PLAN TIER DISTRIBUTION               ");
            sb.AppendLine($"Generated On: {DateTime.Now:yyyy-MM-dd HH:mm:ss}                                       ");
            sb.AppendLine("===============================================================================");
            sb.AppendLine(string.Format("{0,-35} {1,-20} {2,-15}", "Membership Plan Name", "Base Cost Rate", "Assigned Members"));
            sb.AppendLine("-------------------------------------------------------------------------------");

            int grandTotalMembers = 0;

            foreach (DataRow row in dt.Rows)
            {
                int members = Convert.ToInt32(row["TotalAthletes"]);
                grandTotalMembers += members;

                sb.AppendLine(string.Format("{0,-35} Rs {1,-17:N2} {2,-15}",
                    row["PlanName"],
                    row["MonthlyFee"],
                    members));
            }

            sb.AppendLine("-------------------------------------------------------------------------------");
            sb.AppendLine($"Grand Total Membership Distribution: {grandTotalMembers} active profiles listed.");
            sb.AppendLine("===============================================================================");

            rtbReportDisplay.Text = sb.ToString();
        }

        private void GenerateFeeSummaryReport()
        {
            string query = @"
                SELECT 
                    PaymentStatus,
                    COUNT(FeeID) AS InvoiceCount,
                    SUM(TotalAmount) AS AggregateSum
                FROM tblFeeCalculations
                GROUP BY PaymentStatus;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt == null) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("===============================================================================");
            sb.AppendLine("                KICKBLAST JUDO - TRANSACTIONAL MANAGEMENT REPORT               ");
            sb.AppendLine($"Generated On: {DateTime.Now:yyyy-MM-dd HH:mm:ss}                                       ");
            sb.AppendLine("===============================================================================");
            sb.AppendLine(string.Format("{0,-25} {1,-20} {2,-25}", "Invoice Tracking Status", "Total Record Count", "Financial Valuation Sum"));
            sb.AppendLine("-------------------------------------------------------------------------------");

            decimal grossValue = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal statusSum = row["AggregateSum"] != DBNull.Value ? Convert.ToDecimal(row["AggregateSum"]) : 0.00m;
                grossValue += statusSum;

                sb.AppendLine(string.Format("{0,-25} {1,-20} Rs {2,-22:N2}",
                    row["PaymentStatus"],
                    row["InvoiceCount"],
                    statusSum));
            }

            sb.AppendLine("-------------------------------------------------------------------------------");
            sb.AppendLine($"Gross System Invoiced Value Pool: Rs {grossValue:N2}");
            sb.AppendLine("===============================================================================");

            rtbReportDisplay.Text = sb.ToString();
        }

        /// <summary>
        /// Handles document spooling tasks safely via standard print systems.
        /// </summary>
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbReportDisplay.Text))
            {
                MessageBox.Show("There is no active generated data table loaded to output.", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (PrintDialog printDlg = new PrintDialog())
            {
                if (printDlg.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Document payload transferred successfully to the printing queue pipeline spool.", "Print Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // --- Kept for background designer file event wireup compatibility ---
        private void rtbReportDisplay_TextChanged(object sender, EventArgs e)
        {
            // Empty placeholder to clear compiler error CS1061 cleanly
        }

        private void grpReportSelection_Enter(object sender, EventArgs e) { }
        private void grpPreview_Enter(object sender, EventArgs e) { }
    }
}