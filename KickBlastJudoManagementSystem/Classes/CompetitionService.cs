using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class CompetitionService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Populates a grid canvas with all managed tournament configurations rows.
        /// </summary>
        public void LoadCompetitions(DataGridView dgvCompetitions)
        {
            try
            {
                string query = "SELECT CompetitionID, CompetitionName, RegistrationFee FROM tblCompetitions ORDER BY CompetitionID ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    dgvCompetitions.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Tournament Event Logs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. CORE CRUD OPERATIONS (ADD / UPDATE / DELETE)
        // ============================================================================

        /// <summary>
        /// Registers a brand new competition tournament setup matrix into the system ledger.
        /// </summary>
        public void AddCompetition(string competitionName, decimal registrationFee)
        {
            try
            {
                string query = @"INSERT INTO tblCompetitions (CompetitionName, RegistrationFee)
                                 VALUES (@CompetitionName, @RegistrationFee);";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CompetitionName", SqlDbType.NVarChar, 100) { Value = competitionName.Trim() },
                    new SqlParameter("@RegistrationFee", SqlDbType.Decimal) { Value = registrationFee }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Tournament Event Configured Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Competition Matrix: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Modifies the cost parameters or descriptors for an established entry ID.
        /// </summary>
        public void UpdateCompetition(int competitionID, string competitionName, decimal registrationFee)
        {
            try
            {
                string query = @"UPDATE tblCompetitions
                                 SET CompetitionName = @CompetitionName,
                                     RegistrationFee = @RegistrationFee
                                 WHERE CompetitionID = @CompetitionID;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CompetitionID", SqlDbType.Int) { Value = competitionID },
                    new SqlParameter("@CompetitionName", SqlDbType.NVarChar, 100) { Value = competitionName.Trim() },
                    new SqlParameter("@RegistrationFee", SqlDbType.Decimal) { Value = registrationFee }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Tournament Configurations Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Updating Competition Parameters: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Purges a specific tournament configuration out of the database mapping engines.
        /// </summary>
        public void DeleteCompetition(int competitionID)
        {
            try
            {
                string query = "DELETE FROM tblCompetitions WHERE CompetitionID = @CompetitionID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CompetitionID", SqlDbType.Int) { Value = competitionID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Competition Event Deleted Successfully From Registry", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deleting Competition Profile: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 3. UTILITY BOUNDS VALIDATIONS & RE-INITIALIZATION
        // ============================================================================

        /// <summary>
        /// Resets form entry controls to blank values.
        /// </summary>
        public void ClearFields(TextBox txtCompetitionName, TextBox txtRegistrationFee)
        {
            txtCompetitionName.Clear();
            txtRegistrationFee.Clear();
        }

        /// <summary>
        /// Evaluates field entries string formats parameters before committing database updates.
        /// </summary>
        public bool ValidateFields(string competitionName, string registrationFee)
        {
            if (string.IsNullOrWhiteSpace(competitionName))
            {
                MessageBox.Show("Please Enter Tournament Event Title Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(registrationFee))
            {
                MessageBox.Show("Please Enter Registration Entry Fee Pricing", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(registrationFee, out decimal feeValue) || feeValue < 0)
            {
                MessageBox.Show("Registration fee parameter must be a valid positive currency value matching or exceeding zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}