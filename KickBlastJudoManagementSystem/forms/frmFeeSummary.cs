using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.DataAccess;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmFeeSummary : Form
    {
        public frmFeeSummary()
        {
            InitializeComponent();

            // Wire up event handlers programmatically with explicit syntax mappings
            this.Load += new EventHandler(frmFeeSummary_Load);
            this.btnFilter.Click += new EventHandler(btnFilter_Click);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click);
        }

        private void frmFeeSummary_Load(object sender, EventArgs e)
        {
            LoadFeeGrid();
        }

        /// <summary>
        /// Fetches the fee transaction records from the database ledger partition.
        /// </summary>
        private void LoadFeeGrid(string monthFilter = "")
        {
            string query = @"
                SELECT 
                    FeeID, 
                    AthleteName AS [Athlete], 
                    BillingMonth AS [Month], 
                    TotalAmount AS [Total Amount (Rs)], 
                    PaymentStatus AS [Status],
                    GeneratedDate AS [Date Generated]
                FROM tblFeeCalculations";

            SqlParameter[] parameters = null;

            if (!string.IsNullOrEmpty(monthFilter))
            {
                query += " WHERE BillingMonth LIKE @Month OR AthleteName LIKE @Month";
                parameters = new SqlParameter[]
                {
                    new SqlParameter("@Month", SqlDbType.NVarChar, 100) { Value = "%" + monthFilter + "%" }
                };
            }

            query += " ORDER BY GeneratedDate DESC;";

            // Execute the query straight via the central DatabaseHelper tool to bypass CS1061
            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt != null)
            {
                dgvFeeSummary.DataSource = dt;

                // Mask identity index tracking keys safely from viewport canvases
                if (dgvFeeSummary.Columns["FeeID"] != null)
                    dgvFeeSummary.Columns["FeeID"].Visible = false;
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchMonth.Text))
            {
                MessageBox.Show("Please enter a name or billing month to filter search layouts.", "Filter Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadFeeGrid(txtSearchMonth.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchMonth.Clear();
            LoadFeeGrid();
        }

        // --- Kept for designer file event wireup compatibility ---
        private void dgvFeeSummary_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Empty listener placeholder to clear compiler error CS1061 safely
        }

        private void grpFilter_Enter(object sender, EventArgs e) { }
    }
}