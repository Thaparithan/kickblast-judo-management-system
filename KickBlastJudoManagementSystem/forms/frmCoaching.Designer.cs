namespace KickBlastJudoManagementSystem.forms
{
    partial class frmCoaching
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
            this.dgvCoachingLogs = new System.Windows.Forms.DataGridView();
            this.grpCoachingEntry = new System.Windows.Forms.GroupBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.numWeek = new System.Windows.Forms.NumericUpDown();
            this.btnDeleteLog = new System.Windows.Forms.Button();
            this.lblWeek = new System.Windows.Forms.Label();
            this.btnUpdateLog = new System.Windows.Forms.Button();
            this.btnSaveLog = new System.Windows.Forms.Button();
            this.lblHours = new System.Windows.Forms.Label();
            this.cmbAthlete = new System.Windows.Forms.ComboBox();
            this.numHours = new System.Windows.Forms.NumericUpDown();
            this.lblAthleteSelect = new System.Windows.Forms.Label();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoachingLogs)).BeginInit();
            this.grpCoachingEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWeek)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.dgvCoachingLogs);
            this.pnlContent.Controls.Add(this.grpCoachingEntry);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 17;
            // 
            // dgvCoachingLogs
            // 
            this.dgvCoachingLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCoachingLogs.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvCoachingLogs.Location = new System.Drawing.Point(10, 280);
            this.dgvCoachingLogs.MultiSelect = false;
            this.dgvCoachingLogs.Name = "dgvCoachingLogs";
            this.dgvCoachingLogs.ReadOnly = true;
            this.dgvCoachingLogs.RowHeadersWidth = 51;
            this.dgvCoachingLogs.RowTemplate.Height = 24;
            this.dgvCoachingLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCoachingLogs.Size = new System.Drawing.Size(912, 263);
            this.dgvCoachingLogs.TabIndex = 18;
            this.dgvCoachingLogs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCoachingLogs_CellContentClick_1);
            // 
            // grpCoachingEntry
            // 
            this.grpCoachingEntry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCoachingEntry.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpCoachingEntry.Controls.Add(this.btnClearLog);
            this.grpCoachingEntry.Controls.Add(this.numWeek);
            this.grpCoachingEntry.Controls.Add(this.btnDeleteLog);
            this.grpCoachingEntry.Controls.Add(this.lblWeek);
            this.grpCoachingEntry.Controls.Add(this.btnUpdateLog);
            this.grpCoachingEntry.Controls.Add(this.btnSaveLog);
            this.grpCoachingEntry.Controls.Add(this.lblHours);
            this.grpCoachingEntry.Controls.Add(this.cmbAthlete);
            this.grpCoachingEntry.Controls.Add(this.numHours);
            this.grpCoachingEntry.Controls.Add(this.lblAthleteSelect);
            this.grpCoachingEntry.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCoachingEntry.Location = new System.Drawing.Point(13, 13);
            this.grpCoachingEntry.Name = "grpCoachingEntry";
            this.grpCoachingEntry.Size = new System.Drawing.Size(906, 183);
            this.grpCoachingEntry.TabIndex = 17;
            this.grpCoachingEntry.TabStop = false;
            this.grpCoachingEntry.Text = "Weekly Coaching Log";
            // 
            // btnClearLog
            // 
            this.btnClearLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearLog.Location = new System.Drawing.Point(613, 109);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(150, 35);
            this.btnClearLog.TabIndex = 15;
            this.btnClearLog.Text = "Clear Fields";
            this.btnClearLog.UseVisualStyleBackColor = true;
            // 
            // numWeek
            // 
            this.numWeek.DecimalPlaces = 1;
            this.numWeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numWeek.Location = new System.Drawing.Point(613, 55);
            this.numWeek.Maximum = new decimal(new int[] {
            52,
            0,
            0,
            0});
            this.numWeek.Name = "numWeek";
            this.numWeek.Size = new System.Drawing.Size(136, 27);
            this.numWeek.TabIndex = 11;
            // 
            // btnDeleteLog
            // 
            this.btnDeleteLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteLog.Location = new System.Drawing.Point(400, 120);
            this.btnDeleteLog.Name = "btnDeleteLog";
            this.btnDeleteLog.Size = new System.Drawing.Size(150, 35);
            this.btnDeleteLog.TabIndex = 14;
            this.btnDeleteLog.Text = "Delete Log";
            this.btnDeleteLog.UseVisualStyleBackColor = true;
            // 
            // lblWeek
            // 
            this.lblWeek.AutoSize = true;
            this.lblWeek.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWeek.Location = new System.Drawing.Point(622, 35);
            this.lblWeek.Name = "lblWeek";
            this.lblWeek.Size = new System.Drawing.Size(106, 20);
            this.lblWeek.TabIndex = 10;
            this.lblWeek.Text = "Week Number:";
            // 
            // btnUpdateLog
            // 
            this.btnUpdateLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateLog.Location = new System.Drawing.Point(215, 120);
            this.btnUpdateLog.Name = "btnUpdateLog";
            this.btnUpdateLog.Size = new System.Drawing.Size(150, 35);
            this.btnUpdateLog.TabIndex = 13;
            this.btnUpdateLog.Text = "Update Log";
            this.btnUpdateLog.UseVisualStyleBackColor = true;
            // 
            // btnSaveLog
            // 
            this.btnSaveLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveLog.Location = new System.Drawing.Point(34, 120);
            this.btnSaveLog.Name = "btnSaveLog";
            this.btnSaveLog.Size = new System.Drawing.Size(150, 35);
            this.btnSaveLog.TabIndex = 12;
            this.btnSaveLog.Text = "Save Log";
            this.btnSaveLog.UseVisualStyleBackColor = true;
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHours.Location = new System.Drawing.Point(367, 35);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(117, 20);
            this.lblHours.TabIndex = 9;
            this.lblHours.Text = "Coaching Hours:";
            // 
            // cmbAthlete
            // 
            this.cmbAthlete.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAthlete.FormattingEnabled = true;
            this.cmbAthlete.Location = new System.Drawing.Point(20, 55);
            this.cmbAthlete.Name = "cmbAthlete";
            this.cmbAthlete.Size = new System.Drawing.Size(178, 39);
            this.cmbAthlete.TabIndex = 8;
            // 
            // numHours
            // 
            this.numHours.DecimalPlaces = 1;
            this.numHours.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numHours.Location = new System.Drawing.Point(371, 55);
            this.numHours.Name = "numHours";
            this.numHours.Size = new System.Drawing.Size(144, 27);
            this.numHours.TabIndex = 4;
            // 
            // lblAthleteSelect
            // 
            this.lblAthleteSelect.AutoSize = true;
            this.lblAthleteSelect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAthleteSelect.Location = new System.Drawing.Point(20, 35);
            this.lblAthleteSelect.Name = "lblAthleteSelect";
            this.lblAthleteSelect.Size = new System.Drawing.Size(104, 20);
            this.lblAthleteSelect.TabIndex = 3;
            this.lblAthleteSelect.Text = "Select Athlete:";
            // 
            // frmCoaching
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.Name = "frmCoaching";
            this.Text = "frmCoaching";
            this.Load += new System.EventHandler(this.frmCoaching_Load_1);
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCoachingLogs)).EndInit();
            this.grpCoachingEntry.ResumeLayout(false);
            this.grpCoachingEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numWeek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvCoachingLogs;
        private System.Windows.Forms.GroupBox grpCoachingEntry;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.NumericUpDown numWeek;
        private System.Windows.Forms.Button btnDeleteLog;
        private System.Windows.Forms.Label lblWeek;
        private System.Windows.Forms.Button btnUpdateLog;
        private System.Windows.Forms.Button btnSaveLog;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.ComboBox cmbAthlete;
        private System.Windows.Forms.NumericUpDown numHours;
        private System.Windows.Forms.Label lblAthleteSelect;
    }
}