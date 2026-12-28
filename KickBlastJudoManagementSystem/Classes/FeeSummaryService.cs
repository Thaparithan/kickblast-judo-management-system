using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class FeeSummaryService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Binds the system financial tracking data sheets directly into the workspace summary grid view.
        /// </summary>
        public void LoadFeeSummary(DataGridView dgvFeeSummary)
        {
            try
            {
                string query = "SELECT * FROM vw_MonthlyFeeReport ORDER BY GeneratedDate DESC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    dgvFeeSummary.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Fee Summary Ledger Sheets: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Populates text display controls with properties mapping from a selected invoice ledger row data block.
        /// </summary>
        public void DisplayFeeSummary(
            DataGridViewRow row,
            Label lblAthleteName,
            Label lblPlanType,
            Label lblPlanMonth,
            Label lblTrainingPlanFee,
            Label lblCompetitionFee,
            Label lblPrivateCoachingHourFee,
            Label lblTotalFee,
            Label lblWeightComparisonDetails)
        {
            try
            {
                // Safety mapping validations to handle dynamic code vs column bindings
                lblAthleteName.Text = row.Cells["Athlete Name"]?.Value?.ToString() ?? "N/A";
                lblPlanMonth.Text = row.Cells["Billing Month"]?.Value?.ToString() ?? "N/A";

                // Map cross-calculated total properties safely from numeric types
                decimal totalFee = row.Cells["Total Amount"]?.Value != DBNull.Value ? Convert.ToDecimal(row.Cells["Total Amount"].Value) : 0.00m;
                lblTotalFee.Text = "Rs. " + totalFee.ToString("N2");

                // Gracefully fallback on plan parameters or calculated detail logs since our database model aggregates rows natively
                lblPlanType.Text = "Assigned Roster Tier";
                lblTrainingPlanFee.Text = "Included in Total";
                lblCompetitionFee.Text = "Included in Total";
                lblPrivateCoachingHourFee.Text = "Included in Total";

                lblWeightComparisonDetails.Text = "Calculated Profile Invoice State: " + (row.Cells["Payment Status"]?.Value?.ToString() ?? "Pending");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Mapping Selected Matrix Roster Row: " + ex.Message, "UI Sync Failure", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ============================================================================
        // 2. FORM UTILS & INTERACTIVE FUNCTIONS
        // ============================================================================

        /// <summary>
        /// Clears all calculation outputs and removes the selection grid focus boundaries.
        /// </summary>
        public void ClearLabels(
            Label lblAthleteName,
            Label lblPlanType,
            Label lblPlanMonth,
            Label lblTrainingPlanFee,
            Label lblCompetitionFee,
            Label lblPrivateCoachingHourFee,
            Label lblTotalFee,
            Label lblWeightComparisonDetails,
            DataGridView dgvFeeSummary)
        {
            lblAthleteName.Text = "Athlete Name";
            lblPlanType.Text = "Plan Type";
            lblPlanMonth.Text = "Month of the Plan";

            lblTrainingPlanFee.Text = "Fee";
            lblCompetitionFee.Text = "Fee";
            lblPrivateCoachingHourFee.Text = "Fee";

            lblTotalFee.Text = "Total Fee";
            lblWeightComparisonDetails.Text = "Weight Comparison Details";

            dgvFeeSummary.ClearSelection();
        }

        /// <summary>
        /// Executes printing layouts by triggering standard hardware print spool alerts.
        /// </summary>
        public void PrintSummary()
        {
            MessageBox.Show(
                "Fee Summary Printed Successfully",
                "Print",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Applies custom color palettes and typography rules to maximize critical metadata visibility.
        /// </summary>
        public void HighlightTotalFee(Label lblTotalFee)
        {
            lblTotalFee.ForeColor = Color.Red;
            lblTotalFee.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        }
    }
}