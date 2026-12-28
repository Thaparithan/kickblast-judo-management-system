namespace KickBlastJudoManagementSystem.forms
{
    partial class frmCompetitions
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
            this.dgvCompetitions = new System.Windows.Forms.DataGridView();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpCompetitionEntry = new System.Windows.Forms.GroupBox();
            this.lblCompFee = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.numCompFee = new System.Windows.Forms.NumericUpDown();
            this.txtCompName = new System.Windows.Forms.TextBox();
            this.lblCompName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompetitions)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.grpCompetitionEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCompFee)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCompetitions
            // 
            this.dgvCompetitions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCompetitions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvCompetitions.Location = new System.Drawing.Point(10, 294);
            this.dgvCompetitions.MultiSelect = false;
            this.dgvCompetitions.Name = "dgvCompetitions";
            this.dgvCompetitions.ReadOnly = true;
            this.dgvCompetitions.RowHeadersWidth = 51;
            this.dgvCompetitions.RowTemplate.Height = 24;
            this.dgvCompetitions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompetitions.Size = new System.Drawing.Size(912, 249);
            this.dgvCompetitions.TabIndex = 18;
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpCompetitionEntry);
            this.pnlContent.Controls.Add(this.dgvCompetitions);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            // 
            // grpCompetitionEntry
            // 
            this.grpCompetitionEntry.Controls.Add(this.lblCompFee);
            this.grpCompetitionEntry.Controls.Add(this.btnClear);
            this.grpCompetitionEntry.Controls.Add(this.btnDelete);
            this.grpCompetitionEntry.Controls.Add(this.btnUpdate);
            this.grpCompetitionEntry.Controls.Add(this.btnAdd);
            this.grpCompetitionEntry.Controls.Add(this.numCompFee);
            this.grpCompetitionEntry.Controls.Add(this.txtCompName);
            this.grpCompetitionEntry.Controls.Add(this.lblCompName);
            this.grpCompetitionEntry.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCompetitionEntry.Location = new System.Drawing.Point(12, 13);
            this.grpCompetitionEntry.Name = "grpCompetitionEntry";
            this.grpCompetitionEntry.Size = new System.Drawing.Size(907, 258);
            this.grpCompetitionEntry.TabIndex = 19;
            this.grpCompetitionEntry.TabStop = false;
            this.grpCompetitionEntry.Text = "Competition Event Setup";
            // 
            // lblCompFee
            // 
            this.lblCompFee.AutoSize = true;
            this.lblCompFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompFee.Location = new System.Drawing.Point(433, 32);
            this.lblCompFee.Name = "lblCompFee";
            this.lblCompFee.Size = new System.Drawing.Size(148, 20);
            this.lblCompFee.TabIndex = 12;
            this.lblCompFee.Text = "Registration Fee (Rs):";
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(513, 120);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(357, 120);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 35);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete Event";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(189, 120);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 35);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update Event";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(28, 120);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 35);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add Event";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // numCompFee
            // 
            this.numCompFee.DecimalPlaces = 2;
            this.numCompFee.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numCompFee.Location = new System.Drawing.Point(437, 55);
            this.numCompFee.Name = "numCompFee";
            this.numCompFee.Size = new System.Drawing.Size(134, 27);
            this.numCompFee.TabIndex = 3;
            this.numCompFee.ValueChanged += new System.EventHandler(this.numCompFee_ValueChanged);
            // 
            // txtCompName
            // 
            this.txtCompName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCompName.Location = new System.Drawing.Point(24, 58);
            this.txtCompName.Name = "txtCompName";
            this.txtCompName.Size = new System.Drawing.Size(219, 30);
            this.txtCompName.TabIndex = 1;
            // 
            // lblCompName
            // 
            this.lblCompName.AutoSize = true;
            this.lblCompName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompName.Location = new System.Drawing.Point(20, 35);
            this.lblCompName.Name = "lblCompName";
            this.lblCompName.Size = new System.Drawing.Size(139, 20);
            this.lblCompName.TabIndex = 0;
            this.lblCompName.Text = "Competition Name:";
            // 
            // frmCompetitions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmCompetitions";
            this.Text = "frmCompetitions";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompetitions)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.grpCompetitionEntry.ResumeLayout(false);
            this.grpCompetitionEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCompFee)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCompetitions;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpCompetitionEntry;
        private System.Windows.Forms.Label lblCompFee;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.NumericUpDown numCompFee;
        private System.Windows.Forms.TextBox txtCompName;
        private System.Windows.Forms.Label lblCompName;
    }
}