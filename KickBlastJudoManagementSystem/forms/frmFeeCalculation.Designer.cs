namespace KickBlastJudoManagementSystem.forms
{
    partial class frmFeeCalculation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpCalculation = new System.Windows.Forms.GroupBox();
            this.cmbAthlete = new System.Windows.Forms.ComboBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.lblCoaching = new System.Windows.Forms.Label();
            this.numCompetitions = new System.Windows.Forms.NumericUpDown();
            this.lblCompetitions = new System.Windows.Forms.Label();
            this.numCoaching = new System.Windows.Forms.NumericUpDown();
            this.lblMonth = new System.Windows.Forms.Label();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.lblAthlete = new System.Windows.Forms.Label();
            this.grpSummary = new System.Windows.Forms.GroupBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlContent.SuspendLayout();
            this.grpCalculation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCompetitions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoaching)).BeginInit();
            this.grpSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpCalculation);
            this.pnlContent.Controls.Add(this.grpSummary);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            // 
            // grpCalculation
            // 
            this.grpCalculation.Controls.Add(this.cmbAthlete);
            this.grpCalculation.Controls.Add(this.btnClear);
            this.grpCalculation.Controls.Add(this.btnSave);
            this.grpCalculation.Controls.Add(this.btnCalculate);
            this.grpCalculation.Controls.Add(this.lblCoaching);
            this.grpCalculation.Controls.Add(this.numCompetitions);
            this.grpCalculation.Controls.Add(this.lblCompetitions);
            this.grpCalculation.Controls.Add(this.numCoaching);
            this.grpCalculation.Controls.Add(this.lblMonth);
            this.grpCalculation.Controls.Add(this.txtMonth);
            this.grpCalculation.Controls.Add(this.lblAthlete);
            this.grpCalculation.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCalculation.Location = new System.Drawing.Point(33, 25);
            this.grpCalculation.Name = "grpCalculation";
            this.grpCalculation.Size = new System.Drawing.Size(866, 213);
            this.grpCalculation.TabIndex = 19;
            this.grpCalculation.TabStop = false;
            this.grpCalculation.Text = "Monthly Fee Calculation Engine";
            // 
            // cmbAthlete
            // 
            this.cmbAthlete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAthlete.FormattingEnabled = true;
            this.cmbAthlete.Location = new System.Drawing.Point(24, 56);
            this.cmbAthlete.Name = "cmbAthlete";
            this.cmbAthlete.Size = new System.Drawing.Size(125, 39);
            this.cmbAthlete.TabIndex = 12;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(492, 120);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(252, 120);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 35);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "Save Calculation";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(28, 120);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(150, 35);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "Calculate Total";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // lblCoaching
            // 
            this.lblCoaching.AutoSize = true;
            this.lblCoaching.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoaching.Location = new System.Drawing.Point(343, 35);
            this.lblCoaching.Name = "lblCoaching";
            this.lblCoaching.Size = new System.Drawing.Size(117, 20);
            this.lblCoaching.TabIndex = 6;
            this.lblCoaching.Text = "Coaching Hours:";
            // 
            // numCompetitions
            // 
            this.numCompetitions.DecimalPlaces = 2;
            this.numCompetitions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCompetitions.Location = new System.Drawing.Point(497, 58);
            this.numCompetitions.Name = "numCompetitions";
            this.numCompetitions.Size = new System.Drawing.Size(145, 27);
            this.numCompetitions.TabIndex = 5;
            // 
            // lblCompetitions
            // 
            this.lblCompetitions.AutoSize = true;
            this.lblCompetitions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompetitions.Location = new System.Drawing.Point(493, 35);
            this.lblCompetitions.Name = "lblCompetitions";
            this.lblCompetitions.Size = new System.Drawing.Size(156, 20);
            this.lblCompetitions.TabIndex = 4;
            this.lblCompetitions.Text = "Competitions Entered:";
            // 
            // numCoaching
            // 
            this.numCoaching.DecimalPlaces = 1;
            this.numCoaching.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCoaching.Location = new System.Drawing.Point(347, 56);
            this.numCoaching.Name = "numCoaching";
            this.numCoaching.Size = new System.Drawing.Size(113, 27);
            this.numCoaching.TabIndex = 3;
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonth.Location = new System.Drawing.Point(185, 35);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(133, 20);
            this.lblMonth.TabIndex = 2;
            this.lblMonth.Text = "Calculation Month:";
            // 
            // txtMonth
            // 
            this.txtMonth.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMonth.Location = new System.Drawing.Point(181, 58);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.Size = new System.Drawing.Size(137, 30);
            this.txtMonth.TabIndex = 1;
            // 
            // lblAthlete
            // 
            this.lblAthlete.AutoSize = true;
            this.lblAthlete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAthlete.Location = new System.Drawing.Point(20, 35);
            this.lblAthlete.Name = "lblAthlete";
            this.lblAthlete.Size = new System.Drawing.Size(104, 20);
            this.lblAthlete.TabIndex = 0;
            this.lblAthlete.Text = "Select Athlete:";
            // 
            // grpSummary
            // 
            this.grpSummary.Controls.Add(this.richTextBox1);
            this.grpSummary.Controls.Add(this.label1);
            this.grpSummary.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSummary.Location = new System.Drawing.Point(33, 244);
            this.grpSummary.Name = "grpSummary";
            this.grpSummary.Size = new System.Drawing.Size(866, 281);
            this.grpSummary.TabIndex = 20;
            this.grpSummary.TabStop = false;
            this.grpSummary.Text = "Calculation Results";
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(22, 64);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(793, 185);
            this.richTextBox1.TabIndex = 8;
            this.richTextBox1.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(330, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 31);
            this.label1.TabIndex = 7;
            this.label1.Text = "Total Fee Due:";
            // 
            // frmFeeCalculation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmFeeCalculation";
            this.Text = "frmFeeCalculation";
            this.pnlContent.ResumeLayout(false);
            this.grpCalculation.ResumeLayout(false);
            this.grpCalculation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCompetitions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoaching)).EndInit();
            this.grpSummary.ResumeLayout(false);
            this.grpSummary.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpCalculation;
        private System.Windows.Forms.ComboBox cmbAthlete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Label lblCoaching;
        private System.Windows.Forms.NumericUpDown numCompetitions;
        private System.Windows.Forms.Label lblCompetitions;
        private System.Windows.Forms.NumericUpDown numCoaching;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.Label lblAthlete;
        private System.Windows.Forms.GroupBox grpSummary;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Label label1;
    }
}