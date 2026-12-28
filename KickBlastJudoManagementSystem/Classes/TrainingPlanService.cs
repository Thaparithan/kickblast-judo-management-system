using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class TrainingPlanService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Populates a data grid matrix control with all raw training plan tier logs.
        /// </summary>
        public void LoadTrainingPlans(DataGridView dgvTrainingPlans)
        {
            try
            {
                string query = "SELECT * FROM tblTrainingPlans ORDER BY PlanID ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    dgvTrainingPlans.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Training Plans: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. CORE CRUD OPERATIONS (ADD / UPDATE / DELETE)
        // ============================================================================

        /// <summary>
        /// Inserts a brand new training package membership profile into the system ledger.
        /// </summary>
        public void AddTrainingPlan(string planName, decimal monthlyFee, decimal competitionFee, decimal coachingFeePerHour)
        {
            try
            {
                string query = @"INSERT INTO tblTrainingPlans (PlanName, MonthlyFee, CompFeePerEntry, CoachingFeePerHour)
                                 VALUES (@PlanName, @MonthlyFee, @CompFeePerEntry, @CoachingFeePerHour);";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@PlanName", SqlDbType.NVarChar, 50) { Value = planName.Trim() },
                    new SqlParameter("@MonthlyFee", SqlDbType.Decimal) { Value = monthlyFee },
                    new SqlParameter("@CompFeePerEntry", SqlDbType.Decimal) { Value = competitionFee },
                    new SqlParameter("@CoachingFeePerHour", SqlDbType.Decimal) { Value = coachingFeePerHour }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Training Plan Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Training Plan: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Modifies pricing attributes or names for an established training tier record ID.
        /// </summary>
        public void UpdateTrainingPlan(int planID, string planName, decimal monthlyFee, decimal competitionFee, decimal coachingFeePerHour)
        {
            try
            {
                string query = @"UPDATE tblTrainingPlans
                                 SET PlanName = @PlanName,
                                     MonthlyFee = @MonthlyFee,
                                     CompFeePerEntry = @CompFeePerEntry,
                                     CoachingFeePerHour = @CoachingFeePerHour
                                 WHERE PlanID = @PlanID;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@PlanID", SqlDbType.Int) { Value = planID },
                    new SqlParameter("@PlanName", SqlDbType.NVarChar, 50) { Value = planName.Trim() },
                    new SqlParameter("@MonthlyFee", SqlDbType.Decimal) { Value = monthlyFee },
                    new SqlParameter("@CompFeePerEntry", SqlDbType.Decimal) { Value = competitionFee },
                    new SqlParameter("@CoachingFeePerHour", SqlDbType.Decimal) { Value = coachingFeePerHour }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Training Plan Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Updating Training Plan: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Purges a specialized pricing scheme directly out of the database workspace.
        /// </summary>
        public void DeleteTrainingPlan(int planID)
        {
            try
            {
                string query = "DELETE FROM tblTrainingPlans WHERE PlanID = @PlanID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@PlanID", SqlDbType.Int) { Value = planID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Training Plan Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deleting Training Plan: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 3. UTILITY INTERACTION UTILS & VALIDATIONS
        // ============================================================================

        /// <summary>
        /// Clears control values to reset operational layouts.
        /// </summary>
        public void ClearFields(TextBox txtPlanName, TextBox txtMonthlyFee, TextBox txtCompetitionFee, TextBox txtCoachingFeePerHour)
        {
            txtPlanName.Clear();
            txtMonthlyFee.Clear();
            txtCompetitionFee.Clear();
            txtCoachingFeePerHour.Clear();
        }

        /// <summary>
        /// Checks that input fields are populated and contain numeric entries before execution.
        /// </summary>
        public bool ValidateFields(string planName, string monthlyFee, string competitionFee, string coachingFeePerHour)
        {
            if (string.IsNullOrWhiteSpace(planName))
            {
                MessageBox.Show("Please Enter Plan Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(monthlyFee))
            {
                MessageBox.Show("Please Enter Monthly Fee", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(competitionFee))
            {
                MessageBox.Show("Please Enter Competition Fee", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(coachingFeePerHour))
            {
                MessageBox.Show("Please Enter Coaching Fee Per Hour", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(monthlyFee, out decimal monthlyFeeVal) || monthlyFeeVal < 0)
            {
                MessageBox.Show("Monthly Fee must be a valid positive numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(competitionFee, out decimal compFeeVal) || compFeeVal < 0)
            {
                MessageBox.Show("Competition Fee must be a valid positive numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(coachingFeePerHour, out decimal coachFeeVal) || coachFeeVal < 0)
            {
                MessageBox.Show("Coaching Fee Per Hour must be a valid positive numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}