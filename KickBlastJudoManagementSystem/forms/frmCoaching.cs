using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmCoaching : Form
    {
        // Instantiating our dedicated business logic service layer
        private readonly CoachingService _coachingService = new CoachingService();
        private int selectedLogId = -1;

        public frmCoaching()
        {
            InitializeComponent();

            // Wire up event handlers programmatically based on specification names
            this.Load += new EventHandler(frmCoaching_Load);
            this.btnSaveLog.Click += new EventHandler(btnSaveLog_Click);
            this.btnUpdateLog.Click += new EventHandler(btnUpdateLog_Click);
            this.btnDeleteLog.Click += new EventHandler(btnDeleteLog_Click);
            this.btnClearLog.Click += new EventHandler(btnClearLog_Click);
            this.dgvCoachingLogs.CellClick += new DataGridViewCellEventHandler(dgvCoachingLogs_CellClick);
        }

        private void frmCoaching_Load(object sender, EventArgs e)
        {
            LoadAthleteDropdown();
            LoadCoachingGrid();
            ResetFormFields();
        }

        /// <summary>
        /// Populates the athlete selection combo box using the service tier.
        /// </summary>
        private void LoadAthleteDropdown()
        {
            _coachingService.LoadAthletes(cmbAthlete);
        }

        /// <summary>
        /// Fetches historical coaching records via service layers and binds them to the main grid view.
        /// </summary>
        private void LoadCoachingGrid()
        {
            _coachingService.LoadCoachingLogs(dgvCoachingLogs);

            if (dgvCoachingLogs.Columns["LogID"] != null)
                dgvCoachingLogs.Columns["LogID"].Visible = false;
        }

        /// <summary>
        /// CREATE: Commits a new weekly coaching transaction via the service framework.
        /// </summary>
        private void btnSaveLog_Click(object sender, EventArgs e)
        {
            if (cmbAthlete.SelectedValue == null) return;

            string weekText = numWeek.Value.ToString();
            string hoursText = numHours.Value.ToString();

            // Validate inputs formatting structures through business validation rules
            if (!_coachingService.ValidateFields(cmbAthlete.SelectedValue, weekText, hoursText)) return;

            int athleteId = Convert.ToInt32(cmbAthlete.SelectedValue);
            int weekNumber = Convert.ToInt32(numWeek.Value);

            // Dispatch log action execution pipeline
            _coachingService.LogCoachingHours(athleteId, weekNumber, numHours.Value);

            LoadCoachingGrid();
            ResetFormFields();
        }

        /// <summary>
        /// UPDATE: Modifies details of an existing log entry.
        /// </summary>
        private void btnUpdateLog_Click(object sender, EventArgs e)
        {
            if (selectedLogId == -1)
            {
                MessageBox.Show("Please select a coaching log entry from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string weekText = numWeek.Value.ToString();
            string hoursText = numHours.Value.ToString();

            if (!_coachingService.ValidateFields(cmbAthlete.SelectedValue, weekText, hoursText)) return;

            // Service method placeholder handling or standard state mutation query fallback
            string updateQuery = @"
                UPDATE tblCoachingLogs 
                SET AthleteID = @AthleteID, 
                    HoursTrained = @HoursTrained, 
                    WeekNumber = @WeekNumber
                WHERE LogID = @LogID;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@AthleteID", SqlDbType.Int) { Value = cmbAthlete.SelectedValue },
                new SqlParameter("@HoursTrained", SqlDbType.Decimal) { Value = numHours.Value },
                new SqlParameter("@WeekNumber", SqlDbType.Int) { Value = numWeek.Value },
                new SqlParameter("@LogID", SqlDbType.Int) { Value = selectedLogId }
            };

            int result = DatabaseHelper.ExecuteNonQuery(updateQuery, parameters);
            if (result > 0)
            {
                MessageBox.Show("Coaching record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCoachingGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// DELETE: Permanently drops a coaching hours item row index record using service engines.
        /// </summary>
        private void btnDeleteLog_Click(object sender, EventArgs e)
        {
            if (selectedLogId == -1)
            {
                MessageBox.Show("Please select a coaching log entry from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to permanently delete this coaching log entry?",
                                                   "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _coachingService.DeleteCoachingLog(selectedLogId);
                LoadCoachingGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// Grid selection tracking to auto-populate layout controls.
        /// </summary>
        private void dgvCoachingLogs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCoachingLogs.Rows[e.RowIndex];
                if (row.Cells["LogID"].Value != null)
                {
                    selectedLogId = Convert.ToInt32(row.Cells["LogID"].Value);
                    cmbAthlete.Text = row.Cells["AthleteName"]?.Value?.ToString() ?? row.Cells["Athlete Name"]?.Value?.ToString() ?? "";
                    numHours.Value = Convert.ToDecimal(row.Cells["HoursTrained"]?.Value ?? row.Cells["Hours Trained"]?.Value ?? numHours.Minimum);
                    numWeek.Value = Convert.ToInt32(row.Cells["WeekNumber"]?.Value ?? row.Cells["Week Number"]?.Value ?? 1);
                }
            }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            _coachingService.ClearFields(cmbAthlete, numWeek, numHours);
            selectedLogId = -1;
            if (cmbAthlete.Items.Count > 0) cmbAthlete.SelectedIndex = 0;
            cmbAthlete.Focus();
        }

        // --- Kept for designer file event wireup layout compatibility ---
        private void dgvCoachingLogs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCoachingLogs_CellClick(sender, e);
        }

        private void grpCoachingEntry_Enter(object sender, EventArgs e) { }

        private void frmCoaching_Load_1(object sender, EventArgs e)
        {

        }

        private void dgvCoachingLogs_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}