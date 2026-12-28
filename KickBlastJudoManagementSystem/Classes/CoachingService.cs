using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class CoachingService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Populates an active selector control with the athlete roster list.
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
                MessageBox.Show("Error Loading Athletes into Selector: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Binds the complete private coaching log history straight to the workspace DataGridView display matrix.
        /// </summary>
        public void LoadCoachingLogs(DataGridView dgvCoachingLogs)
        {
            try
            {
                string query = @"SELECT cl.LogID, a.AthleteName, cl.WeekNumber, cl.HoursTrained, cl.LoggedDate 
                                 FROM tblCoachingLogs cl
                                 INNER JOIN tblAthletes a ON cl.AthleteID = a.AthleteID
                                 ORDER BY cl.LoggedDate DESC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                if (dt != null)
                {
                    dgvCoachingLogs.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Coaching History Worksheet Logs: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. CORE TRANSACTIONS PIPELINE (ADD / DELETE)
        // ============================================================================

        /// <summary>
        /// Commits a verified weekly private hours training session log entry transaction to the database workspace.
        /// </summary>
        public void LogCoachingHours(int athleteID, int weekNumber, decimal hoursTrained)
        {
            try
            {
                string query = @"INSERT INTO tblCoachingLogs (AthleteID, WeekNumber, HoursTrained, LoggedDate)
                                 VALUES (@AthleteID, @WeekNumber, @HoursTrained, GETDATE());";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", SqlDbType.Int) { Value = athleteID },
                    new SqlParameter("@WeekNumber", SqlDbType.Int) { Value = weekNumber },
                    new SqlParameter("@HoursTrained", SqlDbType.Decimal) { Value = hoursTrained }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Private Coaching Session Time Card Logged Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Logging Time Card Transaction: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Purges an erroneous time logging record row row explicitly using row IDs.
        /// </summary>
        public void DeleteCoachingLog(int logID)
        {
            try
            {
                string query = "DELETE FROM tblCoachingLogs WHERE LogID = @LogID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@LogID", SqlDbType.Int) { Value = logID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Coaching Record Entry Successfully Removed From System", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deleting Logged Time Entry: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 3. VALIDATIONS & UTILITIES
        // ============================================================================

        /// <summary>
        /// Resets control layout entries back to clean baseline indexes.
        /// </summary>
        public void ClearFields(ComboBox cmbSelectAthlete, NumericUpDown numWeekNumber, NumericUpDown numHoursTrained)
        {
            cmbSelectAthlete.SelectedIndex = -1;
            numWeekNumber.Value = 1;
            numHoursTrained.Value = 0;
        }

        /// <summary>
        /// Enforces operational parameters verification boundaries.
        /// </summary>
        public bool ValidateFields(object selectedAthleteValue, string weekText, string hoursText)
        {
            if (selectedAthleteValue == null || string.IsNullOrWhiteSpace(selectedAthleteValue.ToString()))
            {
                MessageBox.Show("Please Select an Athlete from Roster Menu Dropdown", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(weekText, out int week) || week < 1 || week > 52)
            {
                MessageBox.Show("Week number configuration must fall between calendar limits matching weeks 1 and 52.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(hoursText, out decimal hours) || hours < 0 || hours > 5)
            {
                MessageBox.Show("Private coaching entry allocation capacity constraints enforce allocations strictly between 0 and 5 hours.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}