using System;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmCompetitions : Form
    {
        // Instantiating our dedicated business logic service layer
        private readonly CompetitionService _competitionService = new CompetitionService();
        private int selectedCompetitionId = -1;

        public frmCompetitions()
        {
            InitializeComponent();

            // Wire up event handlers programmatically matching specification names
            this.Load += new EventHandler(frmCompetitions_Load);
            this.btnAdd.Click += new EventHandler(btnAdd_Click);
            this.btnUpdate.Click += new EventHandler(btnUpdate_Click);
            this.btnDelete.Click += new EventHandler(btnDelete_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);
            this.dgvCompetitions.CellClick += new DataGridViewCellEventHandler(dgvCompetitions_CellClick);
        }

        private void frmCompetitions_Load(object sender, EventArgs e)
        {
            LoadCompetitionGrid();
            ResetFormFields();
        }

        /// <summary>
        /// Fetches tournament events via service layers and binds them to the DataGridView matrix layout.
        /// </summary>
        private void LoadCompetitionGrid()
        {
            _competitionService.LoadCompetitions(dgvCompetitions);

            // Hide primary identity column from general row views cleanly
            if (dgvCompetitions.Columns["CompetitionID"] != null)
                dgvCompetitions.Columns["CompetitionID"].Visible = false;
        }

        /// <summary>
        /// CREATE: Adds a new competition event record using the service layer.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string compName = txtCompName.Text.Trim();
            string feeText = numCompFee.Value.ToString();

            // Enforce input business rules criteria verification
            if (!_competitionService.ValidateFields(compName, feeText)) return;

            // Execute database commitment
            _competitionService.AddCompetition(compName, numCompFee.Value);

            LoadCompetitionGrid();
            ResetFormFields();
        }

        /// <summary>
        /// UPDATE: Modifies parameters of an existing event row via the service layer.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCompetitionId == -1)
            {
                MessageBox.Show("Please select a competition event from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string compName = txtCompName.Text.Trim();
            string feeText = numCompFee.Value.ToString();

            if (!_competitionService.ValidateFields(compName, feeText)) return;

            // Dispatch update properties mutation
            _competitionService.UpdateCompetition(selectedCompetitionId, compName, numCompFee.Value);

            LoadCompetitionGrid();
            ResetFormFields();
        }

        /// <summary>
        /// DELETE: Safely drops a competition event record through the service system.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCompetitionId == -1)
            {
                MessageBox.Show("Please select a competition event from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to permanently delete this competition event?",
                                                   "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _competitionService.DeleteCompetition(selectedCompetitionId);
                LoadCompetitionGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// Auto-fills selection values back down into layout data boxes on click.
        /// </summary>
        private void dgvCompetitions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCompetitions.Rows[e.RowIndex];
                if (row.Cells["CompetitionID"].Value != null)
                {
                    selectedCompetitionId = Convert.ToInt32(row.Cells["CompetitionID"].Value);
                    txtCompName.Text = row.Cells["CompetitionName"]?.Value?.ToString() ?? row.Cells["Competition Name"]?.Value?.ToString() ?? "";
                    numCompFee.Value = Convert.ToDecimal(row.Cells["RegistrationFee"]?.Value ?? row.Cells["Registration Fee (Rs)"]?.Value ?? numCompFee.Minimum);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            _competitionService.ClearFields(txtCompName, new TextBox { Text = numCompFee.Value.ToString() });
            selectedCompetitionId = -1;
            numCompFee.Value = numCompFee.Minimum;
            txtCompName.Focus();
        }

        private void dgvCompetitions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvCompetitions_CellClick(sender, e);
        }

        private void grpCompetitionEntry_Enter(object sender, EventArgs e) { }

        // --- Legacy Copy-Paste Event Handlers to resolve CS1061 ---
        private void dgvTrainingPlans_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void grpPlanEntry_Enter(object sender, EventArgs e) { }
        private void lblPlanName_Click(object sender, EventArgs e) { }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void numCompFee_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}