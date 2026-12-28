namespace KickBlastJudoManagementSystem.forms
{
    partial class frmCompetitionEntry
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
            this.grpEntryConfig = new System.Windows.Forms.GroupBox();
            this.dtpEntryDate = new System.Windows.Forms.DateTimePicker();
            this.lblEntryDate = new System.Windows.Forms.Label();
            this.cmbCompetition = new System.Windows.Forms.ComboBox();
            this.cmbAthlete = new System.Windows.Forms.ComboBox();
            this.lblCompetition = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRemoveEntry = new System.Windows.Forms.Button();
            this.btnRegisterEntry = new System.Windows.Forms.Button();
            this.lblAthlete = new System.Windows.Forms.Label();
            this.dgvEntries = new System.Windows.Forms.DataGridView();
            this.pnlContent.SuspendLayout();
            this.grpEntryConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpEntryConfig);
            this.pnlContent.Controls.Add(this.dgvEntries);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            // 
            // grpEntryConfig
            // 
            this.grpEntryConfig.Controls.Add(this.dtpEntryDate);
            this.grpEntryConfig.Controls.Add(this.lblEntryDate);
            this.grpEntryConfig.Controls.Add(this.cmbCompetition);
            this.grpEntryConfig.Controls.Add(this.cmbAthlete);
            this.grpEntryConfig.Controls.Add(this.lblCompetition);
            this.grpEntryConfig.Controls.Add(this.btnClear);
            this.grpEntryConfig.Controls.Add(this.btnRemoveEntry);
            this.grpEntryConfig.Controls.Add(this.btnRegisterEntry);
            this.grpEntryConfig.Controls.Add(this.lblAthlete);
            this.grpEntryConfig.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpEntryConfig.Location = new System.Drawing.Point(12, 27);
            this.grpEntryConfig.Name = "grpEntryConfig";
            this.grpEntryConfig.Size = new System.Drawing.Size(908, 223);
            this.grpEntryConfig.TabIndex = 20;
            this.grpEntryConfig.TabStop = false;
            this.grpEntryConfig.Text = "Register Athlete for Competition";
            this.grpEntryConfig.Enter += new System.EventHandler(this.grpEntryConfig_Enter_1);
            // 
            // dtpEntryDate
            // 
            this.dtpEntryDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpEntryDate.Location = new System.Drawing.Point(419, 55);
            this.dtpEntryDate.Name = "dtpEntryDate";
            this.dtpEntryDate.Size = new System.Drawing.Size(200, 27);
            this.dtpEntryDate.TabIndex = 16;
            // 
            // lblEntryDate
            // 
            this.lblEntryDate.AutoSize = true;
            this.lblEntryDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEntryDate.Location = new System.Drawing.Point(415, 35);
            this.lblEntryDate.Name = "lblEntryDate";
            this.lblEntryDate.Size = new System.Drawing.Size(81, 20);
            this.lblEntryDate.TabIndex = 15;
            this.lblEntryDate.Text = "Entry Date:";
            // 
            // cmbCompetition
            // 
            this.cmbCompetition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCompetition.FormattingEnabled = true;
            this.cmbCompetition.Location = new System.Drawing.Point(230, 55);
            this.cmbCompetition.Name = "cmbCompetition";
            this.cmbCompetition.Size = new System.Drawing.Size(146, 31);
            this.cmbCompetition.TabIndex = 14;
            // 
            // cmbAthlete
            // 
            this.cmbAthlete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAthlete.FormattingEnabled = true;
            this.cmbAthlete.Location = new System.Drawing.Point(20, 55);
            this.cmbAthlete.Name = "cmbAthlete";
            this.cmbAthlete.Size = new System.Drawing.Size(146, 31);
            this.cmbAthlete.TabIndex = 13;
            // 
            // lblCompetition
            // 
            this.lblCompetition.AutoSize = true;
            this.lblCompetition.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompetition.Location = new System.Drawing.Point(226, 35);
            this.lblCompetition.Name = "lblCompetition";
            this.lblCompetition.Size = new System.Drawing.Size(139, 20);
            this.lblCompetition.TabIndex = 12;
            this.lblCompetition.Text = "Select Competition:";
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(500, 120);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnRemoveEntry
            // 
            this.btnRemoveEntry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveEntry.Location = new System.Drawing.Point(258, 120);
            this.btnRemoveEntry.Name = "btnRemoveEntry";
            this.btnRemoveEntry.Size = new System.Drawing.Size(150, 35);
            this.btnRemoveEntry.TabIndex = 9;
            this.btnRemoveEntry.Text = "Remove Entry";
            this.btnRemoveEntry.UseVisualStyleBackColor = true;
            // 
            // btnRegisterEntry
            // 
            this.btnRegisterEntry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterEntry.Location = new System.Drawing.Point(28, 120);
            this.btnRegisterEntry.Name = "btnRegisterEntry";
            this.btnRegisterEntry.Size = new System.Drawing.Size(150, 35);
            this.btnRegisterEntry.TabIndex = 8;
            this.btnRegisterEntry.Text = "Register Entry";
            this.btnRegisterEntry.UseVisualStyleBackColor = true;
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
            // dgvEntries
            // 
            this.dgvEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntries.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvEntries.Location = new System.Drawing.Point(10, 291);
            this.dgvEntries.MultiSelect = false;
            this.dgvEntries.Name = "dgvEntries";
            this.dgvEntries.ReadOnly = true;
            this.dgvEntries.RowHeadersWidth = 51;
            this.dgvEntries.RowTemplate.Height = 24;
            this.dgvEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntries.Size = new System.Drawing.Size(912, 252);
            this.dgvEntries.TabIndex = 18;
            // 
            // frmCompetitionEntry
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmCompetitionEntry";
            this.Text = "frmCompetitionEntry";
            this.pnlContent.ResumeLayout(false);
            this.grpEntryConfig.ResumeLayout(false);
            this.grpEntryConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvEntries;
        private System.Windows.Forms.GroupBox grpEntryConfig;
        private System.Windows.Forms.DateTimePicker dtpEntryDate;
        private System.Windows.Forms.Label lblEntryDate;
        private System.Windows.Forms.ComboBox cmbCompetition;
        private System.Windows.Forms.ComboBox cmbAthlete;
        private System.Windows.Forms.Label lblCompetition;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRemoveEntry;
        private System.Windows.Forms.Button btnRegisterEntry;
        private System.Windows.Forms.Label lblAthlete;
    }
}