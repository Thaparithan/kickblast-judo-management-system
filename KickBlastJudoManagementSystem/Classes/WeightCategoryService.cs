using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class WeightCategoryService
    {
        // ============================================================================
        // 1. DATA WORKFLOW LOADERS
        // ============================================================================

        /// <summary>
        /// Populates a grid tracking canvas with all existing system weight limits metrics rows.
        /// </summary>
        public void LoadWeightCategories(DataGridView dgvWeightCategories)
        {
            try
            {
                string query = "SELECT * FROM tblWeightCategories ORDER BY MaxWeightKG ASC;";
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                if (dt != null)
                {
                    dgvWeightCategories.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Weight Categories: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 2. CORE CRUD OPERATIONS (ADD / UPDATE / DELETE)
        // ============================================================================

        /// <summary>
        /// Registers a brand new competition weight boundary threshold row into the master database.
        /// </summary>
        public void AddWeightCategory(string categoryName, decimal maxWeight)
        {
            try
            {
                string query = @"INSERT INTO tblWeightCategories (CategoryName, MaxWeightKG)
                                 VALUES (@CategoryName, @MaxWeightKG);";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50) { Value = categoryName.Trim() },
                    new SqlParameter("@MaxWeightKG", SqlDbType.Decimal) { Value = maxWeight }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Weight Category Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Adding Weight Category: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Modifies the structural descriptors or limits boundary metrics for an established category ID.
        /// </summary>
        public void UpdateWeightCategory(int categoryID, string categoryName, decimal maxWeight)
        {
            try
            {
                string query = @"UPDATE tblWeightCategories
                                 SET CategoryName = @CategoryName,
                                     MaxWeightKG = @MaxWeightKG
                                 WHERE CategoryID = @CategoryID;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CategoryID", SqlDbType.Int) { Value = categoryID },
                    new SqlParameter("@CategoryName", SqlDbType.NVarChar, 50) { Value = categoryName.Trim() },
                    new SqlParameter("@MaxWeightKG", SqlDbType.Decimal) { Value = maxWeight }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Weight Category Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Updating Weight Category: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Purges a tracking division category record entirely from the database engine registry.
        /// </summary>
        public void DeleteWeightCategory(int categoryID)
        {
            try
            {
                string query = "DELETE FROM tblWeightCategories WHERE CategoryID = @CategoryID;";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@CategoryID", SqlDbType.Int) { Value = categoryID }
                };

                int rowsAffected = DatabaseHelper.ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Weight Category Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Deleting Weight Category: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============================================================================
        // 3. UTILITY RUNTIMES & COERCION CHECKING
        // ============================================================================

        /// <summary>
        /// Clears control values to reset operational layouts.
        /// </summary>
        public void ClearFields(TextBox txtCategoryName, TextBox txtMaxWeight)
        {
            txtCategoryName.Clear();
            txtMaxWeight.Clear();
        }

        /// <summary>
        /// Enforces input validation metrics before processing query execution channels.
        /// </summary>
        public bool ValidateFields(string categoryName, string maxWeight)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("Please Enter Category Name", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(maxWeight))
            {
                MessageBox.Show("Please Enter Maximum Weight Threshold", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(maxWeight, out decimal weightValue) || weightValue <= 0)
            {
                MessageBox.Show("Maximum Weight Limit must be a valid positive non-zero numeric metric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}