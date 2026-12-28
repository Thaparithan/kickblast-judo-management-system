using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmTrainingPlans : Form
    {
        private int selectedPlanId = -1;

        public frmTrainingPlans()
        {
            InitializeComponent();

            // Wire up event handlers programmatically with strict operators syntax
            this.Load += new EventHandler(frmTrainingPlans_Load);
            this.btnAdd.Click += new EventHandler(btnAdd_Click);
            this.btnUpdate.Click += new EventHandler(btnUpdate_Click);
            this.btnDelete.Click += new EventHandler(btnDelete_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);
            this.dgvTrainingPlans.CellClick += new DataGridViewCellEventHandler(dgvTrainingPlans_CellClick);
        }

        private void frmTrainingPlans_Load(object sender, EventArgs e)
        {
            LoadPlanGrid();
            ResetFormFields();
        }

        /// <summary>
        /// Fetches the training plan records from the database and binds them to the DataGridView matrix.
        /// </summary>
        private void LoadPlanGrid()
        {
            string query = @"
                SELECT 
                    PlanID, 
                    PlanName AS [Plan Name], 
                    MonthlyFee AS [Monthly Fee (Rs)], 
                    CompFeePerEntry AS [Comp Fee / Entry (Rs)], 
                    CoachingFeePerHour AS [Coaching Fee / Hour (Rs)] 
                FROM tblTrainingPlans;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt != null)
            {
                dgvTrainingPlans.DataSource = dt;

                if (dgvTrainingPlans.Columns["PlanID"] != null)
                    dgvTrainingPlans.Columns["PlanID"].Visible = false;
            }
        }

        /// <summary>
        /// CREATE: Adds a new training plan tier.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string insertQuery = @"
                INSERT INTO tblTrainingPlans (PlanName, MonthlyFee, CompFeePerEntry, CoachingFeePerHour)
                VALUES (@PlanName, @MonthlyFee, @CompFeePerEntry, @CoachingFeePerHour);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanName", SqlDbType.NVarChar, 50) { Value = txtPlanName.Text.Trim() },
                new SqlParameter("@MonthlyFee", SqlDbType.Decimal) { Value = numMonthlyFee.Value },
                new SqlParameter("@CompFeePerEntry", SqlDbType.Decimal) { Value = numCompFee.Value },
                new SqlParameter("@CoachingFeePerHour", SqlDbType.Decimal) { Value = numCoachingFee.Value }
            };

            int result = DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);
            if (result > 0)
            {
                MessageBox.Show("New Training Plan tier created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPlanGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// UPDATE: Modifies details of an existing training plan tier.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPlanId == -1)
            {
                MessageBox.Show("Please select a training plan from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            string updateQuery = @"
                UPDATE tblTrainingPlans 
                SET PlanName = @PlanName, 
                    MonthlyFee = @MonthlyFee, 
                    CompFeePerEntry = @CompFeePerEntry, 
                    CoachingFeePerHour = @CoachingFeePerHour
                WHERE PlanID = @PlanID;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@PlanName", SqlDbType.NVarChar, 50) { Value = txtPlanName.Text.Trim() },
                new SqlParameter("@MonthlyFee", SqlDbType.Decimal) { Value = numMonthlyFee.Value },
                new SqlParameter("@CompFeePerEntry", SqlDbType.Decimal) { Value = numCompFee.Value },
                new SqlParameter("@CoachingFeePerHour", SqlDbType.Decimal) { Value = numCoachingFee.Value },
                new SqlParameter("@PlanID", SqlDbType.Int) { Value = selectedPlanId }
            };

            int result = DatabaseHelper.ExecuteNonQuery(updateQuery, parameters);
            if (result > 0)
            {
                MessageBox.Show("Training Plan tier updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPlanGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// DELETE: Safely drops a training plan tier after verifying no active dependencies exist.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPlanId == -1)
            {
                MessageBox.Show("Please select a training plan from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string checkQuery = "SELECT COUNT(1) FROM tblAthletes WHERE CurrentPlanID = @PlanID;";
            SqlParameter[] checkParams = new SqlParameter[] { new SqlParameter("@PlanID", selectedPlanId) };
            int assignedCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

            if (assignedCount > 0)
            {
                MessageBox.Show($"Cannot delete this plan. There are currently {assignedCount} athlete(s) actively assigned to it.",
                                "Dependency Conflict", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to permanently delete this training plan tier?",
                                                   "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                string deleteQuery = "DELETE FROM tblTrainingPlans WHERE PlanID = @PlanID;";
                SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@PlanID", selectedPlanId) };

                int result = DatabaseHelper.ExecuteNonQuery(deleteQuery, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Training Plan tier deleted cleanly.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPlanGrid();
                    ResetFormFields();
                }
            }
        }

        private void dgvTrainingPlans_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTrainingPlans.Rows[e.RowIndex];
                if (row.Cells["PlanID"].Value != null)
                {
                    selectedPlanId = Convert.ToInt32(row.Cells["PlanID"].Value);
                    txtPlanName.Text = row.Cells["Plan Name"]?.Value?.ToString() ?? "";
                    numMonthlyFee.Value = Convert.ToDecimal(row.Cells["Monthly Fee (Rs)"]?.Value ?? row.Cells["Monthly Fee ($)"]?.Value ?? numMonthlyFee.Minimum);
                    numCompFee.Value = Convert.ToDecimal(row.Cells["Comp Fee / Entry (Rs)"]?.Value ?? row.Cells["Comp Fee / Entry ($)"]?.Value ?? numCompFee.Minimum);
                    numCoachingFee.Value = Convert.ToDecimal(row.Cells["Coaching Fee / Hour (Rs)"]?.Value ?? row.Cells["Coaching Fee / Hour ($)"]?.Value ?? numCoachingFee.Minimum);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            selectedPlanId = -1;
            txtPlanName.Clear();
            numMonthlyFee.Value = numMonthlyFee.Minimum;
            numCompFee.Value = numCompFee.Minimum;
            numCoachingFee.Value = numCoachingFee.Minimum;
            txtPlanName.Focus();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtPlanName.Text.Trim()))
            {
                MessageBox.Show("Training Plan tier name field cannot be left blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // --- Kept for designer file event wireup compatibility ---
        public void dgvTrainingPlans_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvTrainingPlans_CellClick(sender, e);
        }

        public void grpPlanEntry_Enter(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}