using System;
using System.Text;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmFeeCalculation : Form
    {
        // Instantiating our dedicated calculations math engine business logic layer
        private readonly FeeCalculationService _calculationService = new FeeCalculationService();
        private decimal calculatedTotal = 0.00m;

        public frmFeeCalculation()
        {
            InitializeComponent();

            // Wire up actions programmatically with explicit operators to prevent CS0079
            this.Load += new EventHandler(frmFeeCalculation_Load);
            this.btnCalculate.Click += new EventHandler(btnCalculate_Click);
            this.btnSave.Click += new EventHandler(btnSave_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);
        }

        private void frmFeeCalculation_Load(object sender, EventArgs e)
        {
            LoadAthleteDropdown();
            ResetFormFields();
        }

        private void LoadAthleteDropdown()
        {
            _calculationService.LoadAthletes(cmbAthlete);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validate controls entries properties prior to calculation initialization using business rule constraints
            if (!_calculationService.ValidateFields(cmbAthlete.SelectedValue, numCompetitions.Value.ToString(), numCoaching.Value.ToString())) return;

            if (string.IsNullOrWhiteSpace(txtMonth.Text))
            {
                MessageBox.Show("Please specify a billing calculation month.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int athleteId = Convert.ToInt32(cmbAthlete.SelectedValue);
            int competitionsCount = Convert.ToInt32(numCompetitions.Value);
            int coachingHoursCount = Convert.ToInt32(numCoaching.Value);

            // Temporary layout boxes to safely absorb dynamic metrics text strings computed by the engine
            TextBox dummyWeightStatus = new TextBox();
            TextBox dummyCompNote = new TextBox();

            // Fire core math engine workflow logic
            calculatedTotal = _calculationService.CalculateFee(athleteId, competitionsCount, coachingHoursCount, dummyWeightStatus, dummyCompNote);

            if (calculatedTotal <= 0) return;

            // Generate clean calculation statement breakdown view output matching the rich text window
            StringBuilder summaryDetails = new StringBuilder();
            summaryDetails.AppendLine($"Total Fee Due: Rs {calculatedTotal:N2}");
            summaryDetails.AppendLine($"=========================================");
            summaryDetails.AppendLine($" FEE CALCULATION BREAKDOWN - {txtMonth.Text.Trim().ToUpper()}");
            summaryDetails.AppendLine($"=========================================");
            summaryDetails.AppendLine($"Athlete Name       : {cmbAthlete.Text}");
            summaryDetails.AppendLine($"Calculated Weight Metric Status : {dummyWeightStatus.Text}");
            summaryDetails.AppendLine($"Tournament Entry Track Details  : {dummyCompNote.Text}");
            summaryDetails.AppendLine($"-----------------------------------------");
            summaryDetails.AppendLine($"Weekly Private Coaching Units   : {coachingHoursCount} hrs logged");
            summaryDetails.AppendLine($"Monthly Match Registrations Count: {competitionsCount} event(s)");
            summaryDetails.AppendLine($"-----------------------------------------");
            summaryDetails.AppendLine($"GRAND TOTAL DUE    : Rs {calculatedTotal:N2}");
            summaryDetails.AppendLine($"=========================================");

            richTextBox1.Text = summaryDetails.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbAthlete.SelectedValue == null || calculatedTotal <= 0.00m)
            {
                MessageBox.Show("Please execute the calculation sequence before saving transaction logs.", "Action Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int athleteId = Convert.ToInt32(cmbAthlete.SelectedValue);

            // Dispatch compiled parameters array ledger entry directly into the service save processor execution route
            _calculationService.SaveFeeCalculation(athleteId, Convert.ToInt32(numCompetitions.Value), Convert.ToInt32(numCoaching.Value), calculatedTotal, "Processed Logged Record", txtMonth.Text.Trim());

            ResetFormFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            calculatedTotal = 0.00m;
            if (cmbAthlete.Items.Count > 0) cmbAthlete.SelectedIndex = 0;
            txtMonth.Clear();
            numCoaching.Value = numCoaching.Minimum;
            numCompetitions.Value = numCompetitions.Minimum;
            richTextBox1.Text = "Total Fee Due: Rs 0.00";
            cmbAthlete.Focus();
        }

        // --- Compatibility Placeholders to handle background designer event configurations safely ---
        private void grpCalculation_Enter(object sender, EventArgs e) { }
        private void grpSummary_Enter(object sender, EventArgs e) { }
        private void lblCoachingFee_Click(object sender, EventArgs e) { }
        private void richTextBox1_TextChanged(object sender, EventArgs e) { }
    }
}