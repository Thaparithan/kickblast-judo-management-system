using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class FeeCalculationService
    {
        // Constant to standardize weekly scaling formulas
        private const int WeeksPerMonth = 4;

        // ============================================================================
        // 1. DATA LOADERS
        // ============================================================================

        /// <summary>
        /// Populates an active selector control with a baseline profile roster mapping.
        /// </summary>
        public void LoadAthletes(ComboBox cmbSelectAthlete)
        {
            try
            {
                string query = "SELECT AthleteID, AthleteName FROM tblAthletes ORDER BY AthleteName ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    cmbSelectAthlete.DataSource = dt;
                    cmbSelectAthlete.DisplayMember = "AthleteName";
                    cmbSelectAthlete.ValueMember = "AthleteID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Active Athletes: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Reads transactional details using explicit relational boundaries for tracking.
        /// </summary>
        public void LoadAthleteDetails(int athleteID, TextBox txtTrainingPlan, TextBox txtCurrentWeight, TextBox txtWeightCategory)
        {
            try
            {
                string query = @"
                    SELECT tp.PlanName AS TrainingPlan,
                           a.ActualWeightKG,
                           wc.CategoryName AS WeightCategory
                    FROM tblAthletes a
                    INNER JOIN tblTrainingPlans tp ON a.CurrentPlanID = tp.PlanID
                    INNER JOIN tblWeightCategories wc ON a.TargetCategoryID = wc.CategoryID
                    WHERE a.AthleteID = @AthleteID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", athleteID)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtTrainingPlan.Text = row["TrainingPlan"].ToString();
                    txtCurrentWeight.Text = row["ActualWeightKG"].ToString();
                    txtWeightCategory.Text = row["WeightCategory"].ToString();
                }
                else
                {
                    txtTrainingPlan.Clear();
                    txtCurrentWeight.Clear();
                    txtWeightCategory.Clear();
                    MessageBox.Show("Target athlete row profile record not found.", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Athlete Dynamic Details: " + ex.Message, "System Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Refreshes the historical transactional ledger worksheet view logs.
        /// </summary>
        public void LoadFeeCalculations(DataGridView dgvFeeCalculation)
        {
            try
            {
                string query = "SELECT * FROM vw_MonthlyFeeReport ORDER BY GeneratedDate DESC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvFeeCalculation.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Historical Fee Sheets: " + ex.Message, "Execution Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. COMPUTATIONAL MATHEMATICS ENGINE
        // ============================================================================

        /// <summary>
        /// Compiles variables and processes financial algorithms alongside weight categories tracking strings.
        /// </summary>
        public decimal CalculateFee(int athleteID, int competitions, int coachingHours, TextBox txtWeightStatus, TextBox txtCompetitionNote)
        {
            decimal totalFee = 0;

            try
            {
                string query = @"
                    SELECT a.ActualWeightKG,
                           tp.MonthlyFee,
                           tp.CompFeePerEntry,
                           tp.CoachingFeePerHour,
                           wc.MaxWeightKG
                    FROM tblAthletes a
                    INNER JOIN tblTrainingPlans tp ON a.CurrentPlanID = tp.PlanID
                    INNER JOIN tblWeightCategories wc ON a.TargetCategoryID = wc.CategoryID
                    WHERE a.AthleteID = @AthleteID";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", athleteID)
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Athlete tracking record mapping could not be completed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return 0;
                }

                DataRow row = dt.Rows[0];
                decimal currentWeight = Convert.ToDecimal(row["ActualWeightKG"]);
                decimal monthlyFee = Convert.ToDecimal(row["MonthlyFee"]);
                decimal compFeePerEntry = Convert.ToDecimal(row["CompFeePerEntry"]);
                decimal coachingFeePerHour = Convert.ToDecimal(row["CoachingFeePerHour"]);
                decimal maxWeight = Convert.ToDecimal(row["MaxWeightKG"]);

                // Evaluate Weight Categories Discrepancy Status
                if (currentWeight > maxWeight)
                {
                    txtWeightStatus.Text = $"{currentWeight - maxWeight:F2} Kg ABOVE Category";
                }
                else if (currentWeight < maxWeight)
                {
                    txtWeightStatus.Text = $"{maxWeight - currentWeight:F2} Kg BELOW Category";
                }
                else
                {
                    txtWeightStatus.Text = "Exactly At Category Weight";
                }

                // Append Summary Meta Strings Notes
                if (competitions > 0)
                {
                    txtCompetitionNote.Text = "Athlete Participated in Competitions";
                }
                else
                {
                    txtCompetitionNote.Text = "No Competitions This Month";
                }

                // Financial Compilation Formula
                decimal totalCompetitionFee = competitions * compFeePerEntry;
                int totalCoachingHours = coachingHours * WeeksPerMonth;
                decimal totalCoachingFee = totalCoachingHours * coachingFeePerHour;

                totalFee = monthlyFee + totalCompetitionFee + totalCoachingFee;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Processing Calculation Framework Formulas: " + ex.Message, "Runtime Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return totalFee;
        }

        // ============================================================================
        // 3. COMMITMENTS & FORM CONTROL CLEANING
        // ============================================================================

        /// <summary>
        /// Dispatches data straight into the primary stored procedures transactional architecture tracking tables.
        /// </summary>
        public void SaveFeeCalculation(int athleteID, int competitions, int coachingHours, decimal totalFee, string weightStatus, string billingMonth = "")
        {
            if (totalFee <= 0)
            {
                MessageBox.Show("Invalid calculated ledger value. Transaction operation canceled.", "Validation Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Fetch athlete tracking name context to keep alignment structures synced
                string nameQuery = "SELECT AthleteName FROM tblAthletes WHERE AthleteID = @AthleteID;";
                SqlParameter[] nameParams = new SqlParameter[] { new SqlParameter("@AthleteID", athleteID) };
                object nameResult = DatabaseHelper.ExecuteScalar(nameQuery, nameParams);

                if (nameResult == null)
                {
                    MessageBox.Show("Failed to track target user relationship mapping context.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string athleteName = nameResult.ToString();
                string targetBillingMonth = !string.IsNullOrWhiteSpace(billingMonth)
                    ? billingMonth.Trim()
                    : DateTime.Now.ToString("MMMM yyyy");

                // Map and execute sp_SaveFeeCalculation parameters cleanly
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteName", SqlDbType.NVarChar, 100) { Value = athleteName },
                    new SqlParameter("@BillingMonth", SqlDbType.NVarChar, 50) { Value = targetBillingMonth },
                    new SqlParameter("@TotalAmount", SqlDbType.Decimal) { Value = totalFee }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQueryStoredProcedure("sp_SaveFeeCalculation", parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show($"Fee calculation ledger registered successfully for {targetBillingMonth}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Executing Saved Invoice Pipeline Procedure: " + ex.Message, "Database Rejection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears the input field layout surfaces.
        /// </summary>
        public void ClearFields(ComboBox cmbSelectAthlete, TextBox txtTrainingPlan, TextBox txtCurrentWeight, TextBox txtWeightCategory, TextBox txtCompetitions, TextBox txtCoachingHours, TextBox txtWeightStatus, TextBox txtCompetitionNote)
        {
            cmbSelectAthlete.SelectedIndex = -1;
            txtTrainingPlan.Clear();
            txtCurrentWeight.Clear();
            txtWeightCategory.Clear();
            txtCompetitions.Clear();
            txtCoachingHours.Clear();
            txtWeightStatus.Clear();
            txtCompetitionNote.Clear();
        }

        /// <summary>
        /// Controls formatting checking bounds validations parameters.
        /// </summary>
        public bool ValidateFields(object selectedAthleteValue, string competitions, string coachingHours)
        {
            if (selectedAthleteValue == null || string.IsNullOrWhiteSpace(selectedAthleteValue.ToString()))
            {
                MessageBox.Show("Please Select an Athlete from Roster Menu", "Validation Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(competitions))
            {
                MessageBox.Show("Please Specify Registered Competitions Token Counts", "Validation Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(coachingHours))
            {
                MessageBox.Show("Please Enter Regular Weekly Private Coaching Time Tracking Units", "Validation Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(competitions, out int compValue) || compValue < 0)
            {
                MessageBox.Show("Competitions metric must be zero or a positive non-negative integer numeric value.", "Validation Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(coachingHours, out int coachValue) || coachValue < 0 || coachValue > 5)
            {
                MessageBox.Show("Coaching hours constraint threshold rule requires an allocation limit between 0 and 5 weekly units.", "Validation Entry Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}