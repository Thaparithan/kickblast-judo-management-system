using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace KickBlastJudoManagementSystem.DataAccess
{
    public static class DatabaseHelper
    {
        // Configurable SQL Server connection string (override via KICKBLAST_DB_CONNECTION env var)
        private static readonly string ConnectionString =
            Environment.GetEnvironmentVariable("KICKBLAST_DB_CONNECTION") ?? @"Server=.\SQLEXPRESS;Database=KickBlastJudoDB_01;Trusted_Connection=True;";

        /// <summary>
        /// Natively instantiates and opens a connection pipe.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }
            return connection;
        }

        /// <summary>
        /// Executes an isolated SELECT query string and returns a local disconnected DataTable structure.
        /// </summary>
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"SQL Execution Fault: {sqlEx.Message}\nCode: {sqlEx.Number}",
                                "Data Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"General System Exception: {ex.Message}",
                                "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        /// <summary>
        /// Executes INSERT, UPDATE, or DELETE commands using parameterized bindings. Returns affected count integers.
        /// </summary>
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"SQL State Mutate Fault: {sqlEx.Message}\nCode: {sqlEx.Number}",
                                "Data Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"General System Exception: {ex.Message}",
                                "Application Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return rowsAffected;
        }

        /// <summary>
        /// Executes a lookup query returning a single scalar value object (e.g., identity counts or totals).
        /// </summary>
        public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object outputValue = null;
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        outputValue = command.ExecuteScalar();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"SQL Scalar Read Fault: {sqlEx.Message}",
                                "Data Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return outputValue;
        }

        // ============================================================================
        // ADDED WORKFLOWS: STORED PROCEDURE ROUTINES
        // ============================================================================

        /// <summary>
        /// Executes a Stored Procedure query and returns a populated local DataTable structure.
        /// </summary>
        public static DataTable ExecuteStoredProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Stored Procedure Execution Fault: {sqlEx.Message}",
                                "Data Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }

        /// <summary>
        /// Executes a Stored Procedure mutating state (INSERT/UPDATE/DELETE). Returns rows affected count integers.
        /// </summary>
        public static int ExecuteNonQueryStoredProcedure(string procedureName, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    using (SqlCommand command = new SqlCommand(procedureName, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Stored Procedure Non-Query Fault: {sqlEx.Message}",
                                "Data Engine Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return rowsAffected;
        }
    }
}