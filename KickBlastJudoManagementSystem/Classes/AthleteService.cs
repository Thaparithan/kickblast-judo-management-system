using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class AthleteService
    {
        // ============================================================================
        // 1. DATA LOADING METHODS
        // ============================================================================

        /// <summary>
        /// Populates a ComboBox control with available training plan tier names.
        /// </summary>
        public void LoadTrainingPlans(ComboBox cmbTrainingPlan)
        {
            try
            {
                string query = "SELECT PlanName FROM tblTrainingPlans ORDER BY PlanName ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    cmbTrainingPlan.DataSource = dt;
                    cmbTrainingPlan.DisplayMember = "PlanName";
                    cmbTrainingPlan.ValueMember = "PlanName";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Training Plans: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Populates a ComboBox control with system weight category names.
        /// </summary>
        public void LoadWeightCategories(ComboBox cmbWeightCategory)
        {
            try
            {
                string query = "SELECT CategoryName FROM tblWeightCategories ORDER BY MaxWeightKG ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    cmbWeightCategory.DataSource = dt;
                    cmbWeightCategory.DisplayMember = "CategoryName";
                    cmbWeightCategory.ValueMember = "CategoryName";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Weight Categories: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Binds the entire tracking roster view matrix straight into the layout workspace DataGridView.
        /// </summary>
        public void LoadAthletes(DataGridView dgvAthletes)
        {
            try
            {
                string query = "SELECT * FROM vw_AthleteDetails ORDER BY AthleteName ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgvAthletes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Athletes: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. SEARCH & FILTER SELECTION LOGIC
        // ============================================================================

        /// <summary>
        /// Executes wildcard matches against target profile names.
        /// </summary>
        public void SearchAthlete(DataGridView dgvAthletes, string athleteName)
        {
            try
            {
                string query = "SELECT * FROM vw_AthleteDetails WHERE AthleteName LIKE @AthleteName ORDER BY AthleteName ASC;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteName", "%" + athleteName + "%")
                };

                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                dgvAthletes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Searching Athlete: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Filters active registry rows based on training plan assignments.
        /// </summary>
        public void FilterTrainingPlan(DataGridView dgvAthletes, string trainingPlan)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(trainingPlan) || trainingPlan == "All")
                {
                    LoadAthletes(dgvAthletes);
                }
                else
                {
                    string query = "SELECT * FROM vw_AthleteDetails WHERE TrainingPlan = @TrainingPlan ORDER BY AthleteName ASC;";
                    SqlParameter[] parameters = new SqlParameter[]
                    {
                        new SqlParameter("@TrainingPlan", trainingPlan)
                    };

                    DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                    dgvAthletes.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Filtering Athletes: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Obtains the collective system-wide registration headcount total metrics.
        /// </summary>
        public int GetTotalAthletes()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM tblAthletes;";
                object result = DatabaseHelper.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }

        // ============================================================================
        // 3. CORE CRUD OPERATIONS (SAVE / UPDATE / DELETE)
        // ============================================================================

        /// <summary>
        /// Maps foreign keys and inserts a brand new athlete entry transaction ledger row.
        /// </summary>
        public void SaveAthlete(string athleteName, string trainingPlan, decimal actualWeight, string weightCategory)
        {
            try
            {
                int planID = GetPlanIDByName(trainingPlan);
                int categoryID = GetCategoryIDByName(weightCategory);

                if (planID == 0 || categoryID == 0)
                {
                    MessageBox.Show("Failed to map base foreign key categories. Transaction aborted.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = @"INSERT INTO tblAthletes (AthleteName, CurrentPlanID, ActualWeightKG, TargetCategoryID, RegisteredAt)
                                 VALUES (@AthleteName, @CurrentPlanID, @ActualWeightKG, @TargetCategoryID, GETDATE());";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteName", athleteName),
                    new SqlParameter("@CurrentPlanID", planID),
                    new SqlParameter("@ActualWeightKG", actualWeight),
                    new SqlParameter("@TargetCategoryID", categoryID)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Athlete Registered Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Registering Athlete: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates an existing athlete profile row using normalized relational variables.
        /// </summary>
        public void UpdateAthlete(int athleteID, string athleteName, string trainingPlan, decimal actualWeight, string weightCategory)
        {
            try
            {
                int planID = GetPlanIDByName(trainingPlan);
                int categoryID = GetCategoryIDByName(weightCategory);

                if (planID == 0 || categoryID == 0)
                {
                    MessageBox.Show("Failed to resolve relational identifiers.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string query = @"UPDATE tblAthletes 
                                 SET AthleteName = @AthleteName, 
                                     CurrentPlanID = @CurrentPlanID, 
                                     ActualWeightKG = @ActualWeightKG, 
                                     TargetCategoryID = @TargetCategoryID 
                                 WHERE AthleteID = @AthleteID;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", athleteID),
                    new SqlParameter("@AthleteName", athleteName),
                    new SqlParameter("@CurrentPlanID", planID),
                    new SqlParameter("@ActualWeightKG", actualWeight),
                    new SqlParameter("@TargetCategoryID", categoryID)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Athlete Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Updating Athlete: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Deletes an athlete row completely from the system using safe cascading execution models.
        /// </summary>
        public bool DeleteAthlete(int athleteID)
        {
            try
            {
                string query = "DELETE FROM tblAthletes WHERE AthleteID = @AthleteID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", athleteID)
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deleting Athlete Profile: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ============================================================================
        // 4. UTILITY UTILS & DATA VALIDATION FORM HANDLING
        // ============================================================================

        private int GetPlanIDByName(string planName)
        {
            string query = "SELECT PlanID FROM tblTrainingPlans WHERE PlanName = @PlanName;";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@PlanName", planName) };
            object result = DatabaseHelper.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private int GetCategoryIDByName(string categoryName)
        {
            string query = "SELECT CategoryID FROM tblWeightCategories WHERE CategoryName = @CategoryName;";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@CategoryName", categoryName) };
            object result = DatabaseHelper.ExecuteScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Clears text input surfaces and indices to reset operational layouts.
        /// </summary>
        public void ClearFields(TextBox txtAthleteName, ComboBox cmbTrainingPlan, TextBox txtCurrentWeight, ComboBox cmbWeightCategory)
        {
            if (txtAthleteName != null) txtAthleteName.Clear();
            if (txtCurrentWeight != null) txtCurrentWeight.Clear();

            if (cmbTrainingPlan != null) cmbTrainingPlan.SelectedIndex = -1;
            if (cmbWeightCategory != null) cmbWeightCategory.SelectedIndex = -1;
        }

        /// <summary>
        /// Clears form controls including NumericUpDown for weight to reset operational layouts.
        /// </summary>
        public void ClearFields(TextBox txtAthleteName, ComboBox cmbTrainingPlan, NumericUpDown numWeight, ComboBox cmbWeightCategory)
        {
            if (txtAthleteName != null) txtAthleteName.Clear();
            if (numWeight != null) numWeight.Value = numWeight.Minimum;

            if (cmbTrainingPlan != null) cmbTrainingPlan.SelectedIndex = -1;
            if (cmbWeightCategory != null) cmbWeightCategory.SelectedIndex = -1;
        }

        /// <summary>
        /// Performs robust layout-level checking on input variables before dispatching executions.
        /// </summary>
        public bool ValidateFields(string athleteName, string trainingPlan, string currentWeight, string weightCategory)
        {
            if (string.IsNullOrWhiteSpace(athleteName))
            {
                MessageBox.Show("Please Enter Athlete Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(trainingPlan))
            {
                MessageBox.Show("Please Select Training Plan", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(currentWeight))
            {
                MessageBox.Show("Please Enter Current Weight", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(weightCategory))
            {
                MessageBox.Show("Please Select Weight Category", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal weight;
            if (!decimal.TryParse(currentWeight, out weight) || weight <= 0)
            {
                MessageBox.Show("Current Weight Must be a Valid Positive Numeric Value", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}