using System;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmCompetitionEntry : Form
    {
        // Instantiating our dedicated business validation service layer
        private readonly CompetitionEntryService _entryService = new CompetitionEntryService();
        private int selectedEntryId = -1;

        public frmCompetitionEntry()
        {
            InitializeComponent();

            // Wire up explicit actions programmatically based on layout blueprints
            this.Load += new EventHandler(frmCompetitionEntry_Load);
            this.btnRegisterEntry.Click += new EventHandler(btnRegisterEntry_Click);
            this.btnRemoveEntry.Click += new EventHandler(btnRemoveEntry_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);
            this.dgvEntries.CellClick += new DataGridViewCellEventHandler(dgvEntries_CellClick);
        }

        private void frmCompetitionEntry_Load(object sender, EventArgs e)
        {
            LoadDropdownData();
            LoadEntryGrid();
            ResetFormFields();
        }

        /// <summary>
        /// Populates relational lookup values using the business validation layer.
        /// </summary>
        private void LoadDropdownData()
        {
            _entryService.LoadAthletes(cmbAthlete);
            _entryService.LoadCompetitions(cmbCompetition);
        }

        /// <summary>
        /// Combines tracking relationships via service layers and fills data sheets.
        /// </summary>
        private void LoadEntryGrid()
        {
            _entryService.LoadCompetitionEntries(dgvEntries);

            // Keep structural identities masked cleanly
            if (dgvEntries.Columns["EntryID"] != null)
                dgvEntries.Columns["EntryID"].Visible = false;
        }

        /// <summary>
        /// CREATE: Associates an athlete registration directly to a specific tournament match layout.
        /// </summary>
        private void btnRegisterEntry_Click(object sender, EventArgs e)
        {
            if (cmbAthlete.SelectedValue == null || cmbCompetition.SelectedValue == null) return;

            // Validate inputs formatting structures through business validation rules
            if (!_entryService.ValidateFields(cmbAthlete.SelectedValue, cmbCompetition.SelectedValue)) return;

            int athleteId = Convert.ToInt32(cmbAthlete.SelectedValue);
            int competitionId = Convert.ToInt32(cmbCompetition.SelectedValue);

            // Dispatch registry enrollment pipeline (Internally handles duplicate verification checks)
            _entryService.RegisterAthleteForCompetition(athleteId, competitionId);

            LoadEntryGrid();
            ResetFormFields();
        }

        /// <summary>
        /// DELETE: Removes an athlete registration record using service layers.
        /// </summary>
        private void btnRemoveEntry_Click(object sender, EventArgs e)
        {
            if (selectedEntryId == -1)
            {
                MessageBox.Show("Please select an event entry row from the list to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to drop this athlete competition entry?",
                                                   "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _entryService.CancelCompetitionEntry(selectedEntryId);
                LoadEntryGrid();
                ResetFormFields();
            }
        }

        /// <summary>
        /// Populates row metadata mappings upon cell click.
        /// </summary>
        private void dgvEntries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEntries.Rows[e.RowIndex];
                if (row.Cells["EntryID"].Value != null)
                {
                    selectedEntryId = Convert.ToInt32(row.Cells["EntryID"].Value);
                    cmbAthlete.Text = row.Cells["AthleteName"]?.Value?.ToString() ?? row.Cells["Athlete Name"]?.Value?.ToString() ?? "";
                    cmbCompetition.Text = row.Cells["CompetitionName"]?.Value?.ToString() ?? row.Cells["Competition Name"]?.Value?.ToString() ?? "";
                    dtpEntryDate.Value = Convert.ToDateTime(row.Cells["EntryDate"]?.Value ?? row.Cells["Registration Date"]?.Value ?? DateTime.Today);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            _entryService.ClearFields(cmbAthlete, cmbCompetition);
            selectedEntryId = -1;
            if (cmbAthlete.Items.Count > 0) cmbAthlete.SelectedIndex = 0;
            if (cmbCompetition.Items.Count > 0) cmbCompetition.SelectedIndex = 0;
            dtpEntryDate.Value = DateTime.Today;
            cmbAthlete.Focus();
        }

        // --- Kept for designer file copy layout event compatibility ---
        private void dgvEntries_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvEntries_CellClick(sender, e);
        }

        private void grpEntryConfig_Enter(object sender, EventArgs e) { }

        private void dgvEntries_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtCompName_TextChanged(object sender, EventArgs e)
        {

        }

        private void grpEntryConfig_Enter_1(object sender, EventArgs e)
        {

        }
    }
}