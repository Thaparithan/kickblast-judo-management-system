namespace KickBlastJudoManagementSystem.forms
{
    partial class frmTrainingPlans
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
            this.dgvTrainingPlans = new System.Windows.Forms.DataGridView();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpPlanEntry = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.numCoachingFee = new System.Windows.Forms.NumericUpDown();
            this.lblCoachingFee = new System.Windows.Forms.Label();
            this.numCompFee = new System.Windows.Forms.NumericUpDown();
            this.lblCompFee = new System.Windows.Forms.Label();
            this.numMonthlyFee = new System.Windows.Forms.NumericUpDown();
            this.lblMonthlyFee = new System.Windows.Forms.Label();
            this.txtPlanName = new System.Windows.Forms.TextBox();
            this.lblPlanName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainingPlans)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.grpPlanEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCoachingFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCompFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonthlyFee)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTrainingPlans
            // 
            this.dgvTrainingPlans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrainingPlans.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvTrainingPlans.Location = new System.Drawing.Point(10, 330);
            this.dgvTrainingPlans.MultiSelect = false;
            this.dgvTrainingPlans.Name = "dgvTrainingPlans";
            this.dgvTrainingPlans.ReadOnly = true;
            this.dgvTrainingPlans.RowHeadersWidth = 51;
            this.dgvTrainingPlans.RowTemplate.Height = 24;
            this.dgvTrainingPlans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainingPlans.Size = new System.Drawing.Size(912, 213);
            this.dgvTrainingPlans.TabIndex = 18;
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpPlanEntry);
            this.pnlContent.Controls.Add(this.dgvTrainingPlans);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // grpPlanEntry
            // 
            this.grpPlanEntry.Controls.Add(this.btnDelete);
            this.grpPlanEntry.Controls.Add(this.btnClear);
            this.grpPlanEntry.Controls.Add(this.btnUpdate);
            this.grpPlanEntry.Controls.Add(this.btnAdd);
            this.grpPlanEntry.Controls.Add(this.numCoachingFee);
            this.grpPlanEntry.Controls.Add(this.lblCoachingFee);
            this.grpPlanEntry.Controls.Add(this.numCompFee);
            this.grpPlanEntry.Controls.Add(this.lblCompFee);
            this.grpPlanEntry.Controls.Add(this.numMonthlyFee);
            this.grpPlanEntry.Controls.Add(this.lblMonthlyFee);
            this.grpPlanEntry.Controls.Add(this.txtPlanName);
            this.grpPlanEntry.Controls.Add(this.lblPlanName);
            this.grpPlanEntry.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPlanEntry.Location = new System.Drawing.Point(10, 24);
            this.grpPlanEntry.Name = "grpPlanEntry";
            this.grpPlanEntry.Size = new System.Drawing.Size(909, 243);
            this.grpPlanEntry.TabIndex = 19;
            this.grpPlanEntry.TabStop = false;
            this.grpPlanEntry.Text = "Training Plan Configuration";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(513, 120);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 35);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(357, 120);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(189, 120);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 35);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update Plan";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(28, 120);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 35);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add New Plan";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // numCoachingFee
            // 
            this.numCoachingFee.DecimalPlaces = 2;
            this.numCoachingFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCoachingFee.Location = new System.Drawing.Point(315, 58);
            this.numCoachingFee.Name = "numCoachingFee";
            this.numCoachingFee.Size = new System.Drawing.Size(168, 27);
            this.numCoachingFee.TabIndex = 7;
            // 
            // lblCoachingFee
            // 
            this.lblCoachingFee.AutoSize = true;
            this.lblCoachingFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCoachingFee.Location = new System.Drawing.Point(311, 35);
            this.lblCoachingFee.Name = "lblCoachingFee";
            this.lblCoachingFee.Size = new System.Drawing.Size(172, 20);
            this.lblCoachingFee.TabIndex = 6;
            this.lblCoachingFee.Text = "Coaching Fee (Per Hour):";
            // 
            // numCompFee
            // 
            this.numCompFee.DecimalPlaces = 2;
            this.numCompFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCompFee.Location = new System.Drawing.Point(492, 58);
            this.numCompFee.Name = "numCompFee";
            this.numCompFee.Size = new System.Drawing.Size(194, 27);
            this.numCompFee.TabIndex = 5;
            // 
            // lblCompFee
            // 
            this.lblCompFee.AutoSize = true;
            this.lblCompFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompFee.Location = new System.Drawing.Point(493, 35);
            this.lblCompFee.Name = "lblCompFee";
            this.lblCompFee.Size = new System.Drawing.Size(193, 20);
            this.lblCompFee.TabIndex = 4;
            this.lblCompFee.Text = "Competition Fee (Per Entry):";
            // 
            // numMonthlyFee
            // 
            this.numMonthlyFee.DecimalPlaces = 2;
            this.numMonthlyFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numMonthlyFee.Location = new System.Drawing.Point(189, 58);
            this.numMonthlyFee.Name = "numMonthlyFee";
            this.numMonthlyFee.Size = new System.Drawing.Size(107, 27);
            this.numMonthlyFee.TabIndex = 3;
            // 
            // lblMonthlyFee
            // 
            this.lblMonthlyFee.AutoSize = true;
            this.lblMonthlyFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonthlyFee.Location = new System.Drawing.Point(185, 35);
            this.lblMonthlyFee.Name = "lblMonthlyFee";
            this.lblMonthlyFee.Size = new System.Drawing.Size(93, 20);
            this.lblMonthlyFee.TabIndex = 2;
            this.lblMonthlyFee.Text = "Monthly Fee:";
            // 
            // txtPlanName
            // 
            this.txtPlanName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPlanName.Location = new System.Drawing.Point(20, 55);
            this.txtPlanName.Name = "txtPlanName";
            this.txtPlanName.Size = new System.Drawing.Size(158, 30);
            this.txtPlanName.TabIndex = 1;
            // 
            // lblPlanName
            // 
            this.lblPlanName.AutoSize = true;
            this.lblPlanName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlanName.Location = new System.Drawing.Point(20, 35);
            this.lblPlanName.Name = "lblPlanName";
            this.lblPlanName.Size = new System.Drawing.Size(84, 20);
            this.lblPlanName.TabIndex = 0;
            this.lblPlanName.Text = "Plan Name:";
            // 
            // frmTrainingPlans
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmTrainingPlans";
            this.Text = "frmTrainingPlans";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainingPlans)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.grpPlanEntry.ResumeLayout(false);
            this.grpPlanEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCoachingFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCompFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMonthlyFee)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTrainingPlans;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpPlanEntry;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.NumericUpDown numCoachingFee;
        private System.Windows.Forms.Label lblCoachingFee;
        private System.Windows.Forms.NumericUpDown numCompFee;
        private System.Windows.Forms.Label lblCompFee;
        private System.Windows.Forms.NumericUpDown numMonthlyFee;
        private System.Windows.Forms.Label lblMonthlyFee;
        private System.Windows.Forms.TextBox txtPlanName;
        private System.Windows.Forms.Label lblPlanName;
    }
}