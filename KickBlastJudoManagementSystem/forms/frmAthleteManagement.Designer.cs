namespace KickBlastJudoManagementSystem
{
    partial class frmAthleteManagement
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
            this.grpRegistryExplorer = new System.Windows.Forms.GroupBox();
            this.dgvActiveProfiles = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.grpAthleteEntry = new System.Windows.Forms.GroupBox();
            this.btnClearFields = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.cmbWeightCategory = new System.Windows.Forms.ComboBox();
            this.lblWeightCategory = new System.Windows.Forms.Label();
            this.lblPlanTier = new System.Windows.Forms.Label();
            this.cmbPlanTier = new System.Windows.Forms.ComboBox();
            this.numActualWeight = new System.Windows.Forms.NumericUpDown();
            this.lblActualWeight = new System.Windows.Forms.Label();
            this.txtAthleteName = new System.Windows.Forms.TextBox();
            this.lblAthleteName = new System.Windows.Forms.Label();
            this.pnlContent.SuspendLayout();
            this.grpRegistryExplorer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveProfiles)).BeginInit();
            this.grpAthleteEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numActualWeight)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpRegistryExplorer);
            this.pnlContent.Controls.Add(this.grpAthleteEntry);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            // 
            // grpRegistryExplorer
            // 
            this.grpRegistryExplorer.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpRegistryExplorer.Controls.Add(this.dgvActiveProfiles);
            this.grpRegistryExplorer.Controls.Add(this.btnSearch);
            this.grpRegistryExplorer.Controls.Add(this.txtSearchName);
            this.grpRegistryExplorer.Controls.Add(this.lblSearch);
            this.grpRegistryExplorer.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpRegistryExplorer.Location = new System.Drawing.Point(475, 16);
            this.grpRegistryExplorer.Name = "grpRegistryExplorer";
            this.grpRegistryExplorer.Size = new System.Drawing.Size(411, 520);
            this.grpRegistryExplorer.TabIndex = 21;
            this.grpRegistryExplorer.TabStop = false;
            this.grpRegistryExplorer.Text = "Active Athlete Registry";
            // 
            // dgvActiveProfiles
            // 
            this.dgvActiveProfiles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveProfiles.Location = new System.Drawing.Point(15, 95);
            this.dgvActiveProfiles.MultiSelect = false;
            this.dgvActiveProfiles.Name = "dgvActiveProfiles";
            this.dgvActiveProfiles.ReadOnly = true;
            this.dgvActiveProfiles.RowHeadersWidth = 51;
            this.dgvActiveProfiles.RowTemplate.Height = 24;
            this.dgvActiveProfiles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveProfiles.Size = new System.Drawing.Size(375, 406);
            this.dgvActiveProfiles.TabIndex = 10;
            this.dgvActiveProfiles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvActiveProfiles_CellContentClick_1);
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(290, 55);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 27);
            this.btnSearch.TabIndex = 9;
            this.btnSearch.Text = "Filter Registry";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearchName
            // 
            this.txtSearchName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchName.Location = new System.Drawing.Point(15, 55);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(257, 27);
            this.txtSearchName.TabIndex = 2;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.Location = new System.Drawing.Point(15, 35);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(167, 20);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search Profile by Name:";
            // 
            // grpAthleteEntry
            // 
            this.grpAthleteEntry.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpAthleteEntry.Controls.Add(this.btnClearFields);
            this.grpAthleteEntry.Controls.Add(this.btnUpdate);
            this.grpAthleteEntry.Controls.Add(this.btnDelete);
            this.grpAthleteEntry.Controls.Add(this.btnRegister);
            this.grpAthleteEntry.Controls.Add(this.cmbWeightCategory);
            this.grpAthleteEntry.Controls.Add(this.lblWeightCategory);
            this.grpAthleteEntry.Controls.Add(this.lblPlanTier);
            this.grpAthleteEntry.Controls.Add(this.cmbPlanTier);
            this.grpAthleteEntry.Controls.Add(this.numActualWeight);
            this.grpAthleteEntry.Controls.Add(this.lblActualWeight);
            this.grpAthleteEntry.Controls.Add(this.txtAthleteName);
            this.grpAthleteEntry.Controls.Add(this.lblAthleteName);
            this.grpAthleteEntry.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpAthleteEntry.Location = new System.Drawing.Point(72, 16);
            this.grpAthleteEntry.Name = "grpAthleteEntry";
            this.grpAthleteEntry.Size = new System.Drawing.Size(355, 520);
            this.grpAthleteEntry.TabIndex = 20;
            this.grpAthleteEntry.TabStop = false;
            this.grpAthleteEntry.Text = "Athlete Registration & Updates";
            // 
            // btnClearFields
            // 
            this.btnClearFields.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFields.Location = new System.Drawing.Point(175, 345);
            this.btnClearFields.Name = "btnClearFields";
            this.btnClearFields.Size = new System.Drawing.Size(140, 40);
            this.btnClearFields.TabIndex = 11;
            this.btnClearFields.Text = "Clear Form";
            this.btnClearFields.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(175, 290);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(140, 40);
            this.btnUpdate.TabIndex = 10;
            this.btnUpdate.Text = "Update Profile";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(15, 345);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 40);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete Record";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnRegister
            // 
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegister.Location = new System.Drawing.Point(15, 290);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(140, 40);
            this.btnRegister.TabIndex = 8;
            this.btnRegister.Text = "Register New";
            this.btnRegister.UseVisualStyleBackColor = true;
            // 
            // cmbWeightCategory
            // 
            this.cmbWeightCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWeightCategory.FormattingEnabled = true;
            this.cmbWeightCategory.Location = new System.Drawing.Point(15, 235);
            this.cmbWeightCategory.Name = "cmbWeightCategory";
            this.cmbWeightCategory.Size = new System.Drawing.Size(300, 31);
            this.cmbWeightCategory.TabIndex = 7;
            // 
            // lblWeightCategory
            // 
            this.lblWeightCategory.AutoSize = true;
            this.lblWeightCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWeightCategory.Location = new System.Drawing.Point(15, 215);
            this.lblWeightCategory.Name = "lblWeightCategory";
            this.lblWeightCategory.Size = new System.Drawing.Size(177, 20);
            this.lblWeightCategory.TabIndex = 6;
            this.lblWeightCategory.Text = "Target Competition Class:";
            // 
            // lblPlanTier
            // 
            this.lblPlanTier.AutoSize = true;
            this.lblPlanTier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanTier.Location = new System.Drawing.Point(15, 155);
            this.lblPlanTier.Name = "lblPlanTier";
            this.lblPlanTier.Size = new System.Drawing.Size(126, 20);
            this.lblPlanTier.TabIndex = 5;
            this.lblPlanTier.Text = "Training Plan Tier:";
            // 
            // cmbPlanTier
            // 
            this.cmbPlanTier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlanTier.FormattingEnabled = true;
            this.cmbPlanTier.Location = new System.Drawing.Point(15, 175);
            this.cmbPlanTier.Name = "cmbPlanTier";
            this.cmbPlanTier.Size = new System.Drawing.Size(300, 31);
            this.cmbPlanTier.TabIndex = 4;
            // 
            // numActualWeight
            // 
            this.numActualWeight.DecimalPlaces = 2;
            this.numActualWeight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numActualWeight.Location = new System.Drawing.Point(15, 115);
            this.numActualWeight.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numActualWeight.Name = "numActualWeight";
            this.numActualWeight.Size = new System.Drawing.Size(300, 27);
            this.numActualWeight.TabIndex = 3;
            // 
            // lblActualWeight
            // 
            this.lblActualWeight.AutoSize = true;
            this.lblActualWeight.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActualWeight.Location = new System.Drawing.Point(15, 95);
            this.lblActualWeight.Name = "lblActualWeight";
            this.lblActualWeight.Size = new System.Drawing.Size(141, 20);
            this.lblActualWeight.TabIndex = 2;
            this.lblActualWeight.Text = "Current Weight (kg):";
            // 
            // txtAthleteName
            // 
            this.txtAthleteName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAthleteName.Location = new System.Drawing.Point(15, 55);
            this.txtAthleteName.Name = "txtAthleteName";
            this.txtAthleteName.Size = new System.Drawing.Size(300, 27);
            this.txtAthleteName.TabIndex = 1;
            // 
            // lblAthleteName
            // 
            this.lblAthleteName.AutoSize = true;
            this.lblAthleteName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAthleteName.Location = new System.Drawing.Point(15, 35);
            this.lblAthleteName.Name = "lblAthleteName";
            this.lblAthleteName.Size = new System.Drawing.Size(104, 20);
            this.lblAthleteName.TabIndex = 0;
            this.lblAthleteName.Text = "Athlete Name:";
            // 
            // frmAthleteManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmAthleteManagement";
            this.Text = "Athlete Profile Management";
            this.Load += new System.EventHandler(this.frmAthleteManagement_Load);
            this.pnlContent.ResumeLayout(false);
            this.grpRegistryExplorer.ResumeLayout(false);
            this.grpRegistryExplorer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveProfiles)).EndInit();
            this.grpAthleteEntry.ResumeLayout(false);
            this.grpAthleteEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numActualWeight)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpRegistryExplorer;
        private System.Windows.Forms.DataGridView dgvActiveProfiles;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.GroupBox grpAthleteEntry;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.ComboBox cmbWeightCategory;
        private System.Windows.Forms.Label lblWeightCategory;
        private System.Windows.Forms.Label lblPlanTier;
        private System.Windows.Forms.ComboBox cmbPlanTier;
        private System.Windows.Forms.NumericUpDown numActualWeight;
        private System.Windows.Forms.Label lblActualWeight;
        private System.Windows.Forms.TextBox txtAthleteName;
        private System.Windows.Forms.Label lblAthleteName;
    }
}

