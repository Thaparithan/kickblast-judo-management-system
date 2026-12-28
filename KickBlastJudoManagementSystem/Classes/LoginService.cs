using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.BusinessLogic
{
    internal class LoginService
    {
        // ============================================================================
        // 1. DATA VALIDATION RUNTIMES
        // ============================================================================

        /// <summary>
        /// Validates form inputs before execution pathways are invoked.
        /// </summary>
        public bool ValidateFields(string username, string password)
        {
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please Enter Username", "Authentication Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please Enter Password", "Authentication Guard", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // ============================================================================
        // 2. AUTHENTICATION EXECUTION PIPELINE
        // ============================================================================

        /// <summary>
        /// Queries the database security matrix using safe stored procedure parameters.
        /// </summary>
        public bool Login(string username, string password)
        {
            try
            {
                // Map procedure execution values parameters array
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", SqlDbType.NVarChar, 50) { Value = username.Trim() },
                    new SqlParameter("@Password", SqlDbType.NVarChar, 50) { Value = password.Trim() }
                };

                // Run validation routine via the core data proxy layer
                DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_ValidateLogin", parameters);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow userRow = dt.Rows[0];
                    string role = userRow["UserRole"]?.ToString() ?? "Operator";

                    MessageBox.Show($"Login Successful! Welcome role: {role}.", "Access Granted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password configuration credentials.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("System Gateway Session Error: " + ex.Message, "Authentication Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ============================================================================
        // 3. CLEANING UTILS
        // ============================================================================

        /// <summary>
        /// Clears control values to prepare for a fresh authorization request.
        /// </summary>
        public void ClearFields(TextBox txtUsername, TextBox txtPassword)
        {
            txtUsername.Clear();
            txtPassword.Clear();
        }
    }
}