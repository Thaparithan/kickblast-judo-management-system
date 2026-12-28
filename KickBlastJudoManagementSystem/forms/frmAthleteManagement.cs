using System;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;

namespace KickBlastJudoManagementSystem
{
    public partial class frmAthleteManagement : Form
    {
        private readonly AthleteService _athleteService = new AthleteService();
        private int selectedAthleteId = -1;

        public frmAthleteManagement()
        {
            InitializeComponent();

            this.Load += new EventHandler(frmAthleteManagement_Load);
            this.btnRegister.Click += new EventHandler(btnRegister_Click);
            this.btnUpdate.Click += new EventHandler(btnUpdate_Click);
            this.btnDelete.Click += new EventHandler(btnDelete_Click);
            this.btnClearFields.Click += new EventHandler(btnClearFields_Click);
            this.btnSearch.Click += new EventHandler(btnSearch_Click);
            this.dgvActiveProfiles.CellClick += new DataGridViewCellEventHandler(dgvActiveProfiles_CellClick);
        }

        private void frmAthleteManagement_Load(object sender, EventArgs e)
        {
            LoadDropdownData();
            LoadAthleteGrid();
            ResetFormFields();
        }

        private void LoadDropdownData()
        {
            _athleteService.LoadTrainingPlans(cmbPlanTier);
            _athleteService.LoadWeightCategories(cmbWeightCategory);
        }

        private void LoadAthleteGrid(string searchName = "")
        {
            if (string.IsNullOrEmpty(searchName))
            {
                _athleteService.LoadAthletes(dgvActiveProfiles);
            }
            else
            {
                _athleteService.SearchAthlete(dgvActiveProfiles, searchName);
            }

            if (dgvActiveProfiles.Columns["AthleteID"] != null)
                dgvActiveProfiles.Columns["AthleteID"].Visible = false;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtAthleteName.Text.Trim();
            string plan = cmbPlanTier.Text;
            string weightStr = numActualWeight.Value.ToString();
            string category = cmbWeightCategory.Text;

            if (!_athleteService.ValidateFields(name, plan, weightStr, category)) return;

            _athleteService.SaveAthlete(name, plan, numActualWeight.Value, category);

            LoadAthleteGrid();
            ResetFormFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAthleteId == -1)
            {
                MessageBox.Show("Please select an athlete from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = txtAthleteName.Text.Trim();
            string plan = cmbPlanTier.Text;
            string weightStr = numActualWeight.Value.ToString();
            string category = cmbWeightCategory.Text;

            if (!_athleteService.ValidateFields(name, plan, weightStr, category)) return;

            _athleteService.UpdateAthlete(selectedAthleteId, name, plan, numActualWeight.Value, category);

            LoadAthleteGrid();
            ResetFormFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAthleteId == -1)
            {
                MessageBox.Show("Please select an athlete from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to permanently delete this athlete profile?",
                                                   "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                bool isDeleted = _athleteService.DeleteAthlete(selectedAthleteId);
                if (isDeleted)
                {
                    MessageBox.Show("Athlete deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAthleteGrid();
                    ResetFormFields();
                }
                else
                {
                    MessageBox.Show("Failed to delete athlete profile. Please check if related dependencies exist or try again.",
                                    "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAthleteGrid(txtSearchName.Text.Trim());
        }

        private void dgvActiveProfiles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvActiveProfiles.Rows[e.RowIndex];

                if (dgvActiveProfiles.Columns.Contains("AthleteID") && row.Cells["AthleteID"].Value != null && row.Cells["AthleteID"].Value != DBNull.Value)
                {
                    selectedAthleteId = Convert.ToInt32(row.Cells["AthleteID"].Value);
                    txtAthleteName.Text = GetCellValue(row, "AthleteName", "Athlete Name");

                    string weightStr = GetCellValue(row, "ActualWeightKG", "Weight (kg)");
                    if (decimal.TryParse(weightStr, out decimal parsedWeight) && parsedWeight >= numActualWeight.Minimum && parsedWeight <= numActualWeight.Maximum)
                    {
                        numActualWeight.Value = parsedWeight;
                    }
                    else
                    {
                        numActualWeight.Value = numActualWeight.Minimum;
                    }

                    cmbPlanTier.Text = GetCellValue(row, "TrainingPlan", "Training Plan");
                    cmbWeightCategory.Text = GetCellValue(row, "WeightCategory", "Target Category");
                }
            }
        }

        private string GetCellValue(DataGridViewRow row, params string[] columnNames)
        {
            foreach (string col in columnNames)
            {
                if (dgvActiveProfiles.Columns.Contains(col))
                {
                    object val = row.Cells[col].Value;
                    if (val != null && val != DBNull.Value)
                    {
                        return val.ToString();
                    }
                }
            }
            return "";
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            txtAthleteName.Clear();
            txtSearchName.Clear();
            selectedAthleteId = -1;
            numActualWeight.Value = numActualWeight.Minimum;

            if (cmbPlanTier.Items.Count > 0) cmbPlanTier.SelectedIndex = 0;
            if (cmbWeightCategory.Items.Count > 0) cmbWeightCategory.SelectedIndex = 0;

            txtAthleteName.Focus();
        }

        private void dgvActiveProfiles_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}