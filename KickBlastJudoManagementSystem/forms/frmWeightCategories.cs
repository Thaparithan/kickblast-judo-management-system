using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmWeightCategories : Form
    {
        private int selectedCategoryId = -1;

        public frmWeightCategories()
        {
            InitializeComponent();

            // Wire up event handlers programmatically using the precise specification names
            this.Load += new EventHandler(frmWeightCategories_Load);
            this.btnAdd.Click += new EventHandler(btnAdd_Click);
            this.btnUpdate.Click += new EventHandler(btnUpdate_Click);
            this.btnDelete.Click += new EventHandler(btnDelete_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);
            this.dgvWeightCategories.CellClick += new DataGridViewCellEventHandler(dgvWeightCategories_CellClick);
        }

        private void frmWeightCategories_Load(object sender, EventArgs e)
        {
            LoadCategoryGrid();
            ResetFormFields();
        }

        /// <summary>
        /// Fetches the weight categories from the database and binds them to the DataGridView.
        /// </summary>
        private void LoadCategoryGrid()
        {
            string query = @"
                SELECT 
                    CategoryID, 
                    CategoryName AS [Category Name], 
                    MaxWeightKG AS [Upper Limit (kg)] 
                FROM tblWeightCategories;";

            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            if (dt != null)
            {
                dgvWeightCategories.DataSource = dt;

                // Hide the primary key column from regular display views cleanly
                if (dgvWeightCategories.Columns["CategoryID"] != null)
                    dgvWeightCategories.Columns["CategoryID"].Visible = false;
            }
        }

        /// <summary>
        /// CREATE: Adds a new weight category.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            string insertQuery = @"
                INSERT INTO tblWeightCategories (CategoryName, MaxWeightKG)
                VALUES (@CategoryName, @MaxWeightKG);";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50) { Value = txtCategoryName.Text.Trim() },
                new SqlParameter("@MaxWeightKG", SqlDbType.Decimal) { Value = numUpperBound.Value }
            };

            int result = DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);
            if (result > 0)
            {
                MessageBox.Show("New Weight Category established successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCategoryGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// UPDATE: Modifies details of an existing weight category.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please select a weight category from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;

            string updateQuery = @"
                UPDATE tblWeightCategories 
                SET CategoryName = @CategoryName, 
                    MaxWeightKG = @MaxWeightKG
                WHERE CategoryID = @CategoryID;";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50) { Value = txtCategoryName.Text.Trim() },
                new SqlParameter("@MaxWeightKG", SqlDbType.Decimal) { Value = numUpperBound.Value },
                new SqlParameter("@CategoryID", SqlDbType.Int) { Value = selectedCategoryId }
            };

            int result = DatabaseHelper.ExecuteNonQuery(updateQuery, parameters);
            if (result > 0)
            {
                MessageBox.Show("Weight Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCategoryGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// DELETE: Safely drops a weight category after verifying no active dependencies exist.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Please select a weight category from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if athletes are currently assigned to this category to avoid foreign key errors
            string checkQuery = "SELECT COUNT(1) FROM tblAthletes WHERE TargetCategoryID = @CategoryID;";
            SqlParameter[] checkParams = new SqlParameter[] { new SqlParameter("@CategoryID", selectedCategoryId) };
            int assignedCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

            if (assignedCount > 0)
            {
                MessageBox.Show($"Cannot delete this category. There are currently {assignedCount} athlete(s) assigned to it.",
                                "Dependency Conflict", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to permanently delete this weight category?",
                                                   "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                string deleteQuery = "DELETE FROM tblWeightCategories WHERE CategoryID = @CategoryID;";
                SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@CategoryID", selectedCategoryId) };

                int result = DatabaseHelper.ExecuteNonQuery(deleteQuery, parameters);
                if (result > 0)
                {
                    MessageBox.Show("Weight Category deleted cleanly.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategoryGrid();
                    ResetFormFields();
                }
            }
        }

        /// <summary>
        /// Populates form inputs when a row item is selected inside the DataGridView layout.
        /// </summary>
        private void dgvWeightCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvWeightCategories.Rows[e.RowIndex];
                if (row.Cells["CategoryID"].Value != null)
                {
                    selectedCategoryId = Convert.ToInt32(row.Cells["CategoryID"].Value);
                    txtCategoryName.Text = row.Cells["Category Name"]?.Value?.ToString() ?? "";
                    numUpperBound.Value = Convert.ToDecimal(row.Cells["Upper Limit (kg)"]?.Value ?? numUpperBound.Minimum);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            selectedCategoryId = -1;
            txtCategoryName.Clear();
            numUpperBound.Value = numUpperBound.Minimum;
            txtCategoryName.Focus();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrEmpty(txtCategoryName.Text.Trim()))
            {
                MessageBox.Show("Weight Category name field cannot be left blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (numUpperBound.Value <= 0)
            {
                MessageBox.Show("Please enter a valid upper limit weight parameter value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // --- Kept for designer file event wireup compatibility ---
        private void dgvWeightCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvWeightCategories_CellClick(sender, e);
        }

        private void grpCategoryEntry_Enter(object sender, EventArgs e)
        {

        }
    }
}