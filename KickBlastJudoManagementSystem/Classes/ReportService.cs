using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class ReportService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Populates a data grid control with the complete master historical calculation logs.
        /// </summary>
        public void LoadReports(DataGridView dgvReports)
        {
            try
            {
                string query = "SELECT * FROM vw_MonthlyFeeReport ORDER BY GeneratedDate DESC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Master Reports: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Processes string filtering conditions to aggregate totals and refresh analytical dashboard labels.
        /// </summary>
        public void GenerateMonthlyReport(
            DataGridView dgvReports,
            string month,
            string year,
            Label lblTotalAthletes,
            Label lblTotalRevenue)
        {
            try
            {
                // Concatenate input parameters to match the system's combined string format (e.g., "July 2026")
                string targetBillingMonth = $"{month} {year}";

                string query = @"SELECT * 
                                 FROM vw_MonthlyFeeReport 
                                 WHERE BillingMonth = @BillingMonth 
                                 ORDER BY AthleteName ASC;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@BillingMonth", SqlDbType.NVarChar, 50) { Value = targetBillingMonth }
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt != null)
                {
                    dgvReports.DataSource = dt;

                    // Compute Count Metrics
                    lblTotalAthletes.Text = dt.Rows.Count.ToString();

                    // Aggregate Total Revenue Performance Metrics
                    decimal totalRevenue = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["TotalAmount"] != DBNull.Value)
                        {
                            totalRevenue += Convert.ToDecimal(row["TotalAmount"]);
                        }
                    }

                    lblTotalRevenue.Text = "Rs. " + totalRevenue.ToString("N2");
                }
                else
                {
                    dgvReports.DataSource = null;
                    lblTotalAthletes.Text = "0";
                    lblTotalRevenue.Text = "Rs. 0.00";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Generating Analytical Summary Metrics: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. INTERACTIVE UI UTILS & CONSTRAINTS
        // ============================================================================

        /// <summary>
        /// Populates standard dropdown selectors with chronological operating year bounds.
        /// </summary>
        public void LoadYears(ComboBox cmbYear)
        {
            cmbYear.Items.Clear();
            cmbYear.Items.Add("2025");
            cmbYear.Items.Add("2026");
            cmbYear.Items.Add("2027");
            cmbYear.Items.Add("2028");
            cmbYear.Items.Add("2029");
            cmbYear.Items.Add("2030");
        }

        /// <summary>
        /// Resets reporting field layouts back to empty baselines.
        /// </summary>
        public void ClearReport(
            ComboBox cmbMonth,
            ComboBox cmbYear,
            DataGridView dgvReports,
            Label lblTotalAthletes,
            Label lblTotalRevenue)
        {
            cmbMonth.SelectedIndex = -1;
            cmbYear.SelectedIndex = -1;

            dgvReports.DataSource = null;

            lblTotalAthletes.Text = "Athletes";
            lblTotalRevenue.Text = "Total Revenue";
        }

        /// <summary>
        /// Enforces basic completeness checking on criteria items prior to query execution.
        /// </summary>
        public bool ValidateFields(string month, string year)
        {
            if (string.IsNullOrWhiteSpace(month))
            {
                MessageBox.Show("Please Select target processing Month criteria context.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(year))
            {
                MessageBox.Show("Please Select target operational Year configuration criteria.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}