using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class CompetitionEntryService
    {
        // ============================================================================
        // 1. DATA WORKFLOW UI LOADERS
        // ============================================================================

        /// <summary>
        /// Populates an active selector control menu with the entire athlete registry dataset.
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
                MessageBox.Show("Error Loading Athlete Menu Items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Populates a dropdown menu selector control with configured competition event rows.
        /// </summary>
        public void LoadCompetitions(ComboBox cmbSelectCompetition)
        {
            try
            {
                string query = "SELECT CompetitionID, CompetitionName FROM tblCompetitions ORDER BY CompetitionName ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    cmbSelectCompetition.DataSource = dt;
                    cmbSelectCompetition.DisplayMember = "CompetitionName";
                    cmbSelectCompetition.ValueMember = "CompetitionID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Competitions Menu Items: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Binds the complete tournament mapping enrollment sheet matrix into the active workspace grid view.
        /// </summary>
        public void LoadCompetitionEntries(DataGridView dgvCompetitionEntries)
        {
            try
            {
                string query = @"SELECT ce.EntryID, a.AthleteName, c.CompetitionName, ce.EntryDate 
                                 FROM tblCompetitionEntries ce
                                 INNER JOIN tblAthletes a ON ce.AthleteID = a.AthleteID
                                 INNER JOIN tblCompetitions c ON ce.CompetitionID = c.CompetitionID
                                 ORDER BY ce.EntryDate DESC;";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                if (dt != null)
                {
                    dgvCompetitionEntries.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Active Registration Log Data Sheets: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. CORE ENROLLMENT PIPELINE OPERATORS (REGISTER / CANCEL)
        // ============================================================================

        /// <summary>
        /// Links an active athlete to a specific tournament configuration event after validating constraint metrics.
        /// </summary>
        public void RegisterAthleteForCompetition(int athleteID, int competitionID)
        {
            try
            {
                // Enforce safety boundary checks to block duplicate matching mapping entries
                string duplicateCheckQuery = "SELECT COUNT(*) FROM tblCompetitionEntries WHERE AthleteID = @AthleteID AND CompetitionID = @CompetitionID;";
                SqlParameter[] checkParams = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", athleteID),
                    new SqlParameter("@CompetitionID", competitionID)
                };

                object checkResult = DatabaseHelper.ExecuteScalar(duplicateCheckQuery, checkParams);
                if (checkResult != null && Convert.ToInt32(checkResult) > 0)
                {
                    MessageBox.Show("This athlete profile is already registered for the selected tournament event configuration.", "Validation Guard Exception", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Execute transactional ledger insert
                string query = @"INSERT INTO tblCompetitionEntries (AthleteID, CompetitionID, EntryDate)
                                 VALUES (@AthleteID, @CompetitionID, GETDATE());";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@AthleteID", SqlDbType.Int) { Value = athleteID },
                    new SqlParameter("@CompetitionID", SqlDbType.Int) { Value = competitionID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Athlete Successfully Enrolled into Target Tournament Event", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Committing Competition Roster Registration: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Cancels a tournament registry slot mapping row immediately out of the ledger workspace collection using entry IDs.
        /// </summary>
        public void CancelCompetitionEntry(int entryID)
        {
            try
            {
                string query = "DELETE FROM tblCompetitionEntries WHERE EntryID = @EntryID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@EntryID", SqlDbType.Int) { Value = entryID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Registration Slot Canceled Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Purging Roster Slot Registration Entry: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 3. INTERACTION UTILS & GRACEFUL VALIDATIONS
        // ============================================================================

        /// <summary>
        /// Clears dropdown selector targets configurations.
        /// </summary>
        public void ClearFields(ComboBox cmbSelectAthlete, ComboBox cmbSelectCompetition)
        {
            cmbSelectAthlete.SelectedIndex = -1;
            cmbSelectCompetition.SelectedIndex = -1;
        }

        /// <summary>
        /// Controls verification testing routines criteria parameters checks before processing queries.
        /// </summary>
        public bool ValidateFields(object selectedAthleteValue, object selectedCompetitionValue)
        {
            if (selectedAthleteValue == null || string.IsNullOrWhiteSpace(selectedAthleteValue.ToString()))
            {
                MessageBox.Show("Please Choose a Target Athlete Profile from the Roster Menu", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (selectedCompetitionValue == null || string.IsNullOrWhiteSpace(selectedCompetitionValue.ToString()))
            {
                MessageBox.Show("Please Choose a Configured Target Competition Event from the Dropdown Options", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}