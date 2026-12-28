namespace KickBlastJudoManagementSystem.forms
{
    partial class frmReports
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
            this.grpReportSelection = new System.Windows.Forms.GroupBox();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblReportType = new System.Windows.Forms.Label();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.rtbReportDisplay = new System.Windows.Forms.RichTextBox();
            this.grpReportSelection.SuspendLayout();
            this.grpPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpReportSelection
            // 
            this.grpReportSelection.Controls.Add(this.cmbReportType);
            this.grpReportSelection.Controls.Add(this.btnPrint);
            this.grpReportSelection.Controls.Add(this.btnGenerate);
            this.grpReportSelection.Controls.Add(this.lblReportType);
            this.grpReportSelection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpReportSelection.Location = new System.Drawing.Point(28, 42);
            this.grpReportSelection.Name = "grpReportSelection";
            this.grpReportSelection.Size = new System.Drawing.Size(886, 200);
            this.grpReportSelection.TabIndex = 5;
            this.grpReportSelection.TabStop = false;
            this.grpReportSelection.Text = "System Report Generation";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Location = new System.Drawing.Point(162, 35);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(177, 28);
            this.cmbReportType.TabIndex = 12;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Location = new System.Drawing.Point(448, 117);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(150, 35);
            this.btnPrint.TabIndex = 9;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerate.Location = new System.Drawing.Point(448, 31);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(150, 35);
            this.btnGenerate.TabIndex = 8;
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.UseVisualStyleBackColor = true;
            // 
            // lblReportType
            // 
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportType.Location = new System.Drawing.Point(20, 35);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(136, 20);
            this.lblReportType.TabIndex = 0;
            this.lblReportType.Text = "Select Report Type:";
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.rtbReportDisplay);
            this.grpPreview.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPreview.Location = new System.Drawing.Point(28, 260);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(886, 270);
            this.grpPreview.TabIndex = 8;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Report Preview";
            // 
            // rtbReportDisplay
            // 
            this.rtbReportDisplay.Location = new System.Drawing.Point(22, 26);
            this.rtbReportDisplay.Name = "rtbReportDisplay";
            this.rtbReportDisplay.Size = new System.Drawing.Size(620, 223);
            this.rtbReportDisplay.TabIndex = 8;
            this.rtbReportDisplay.Text = "";
            this.rtbReportDisplay.TextChanged += new System.EventHandler(this.rtbReportDisplay_TextChanged);
            // 
            // frmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.grpReportSelection);
            this.Name = "frmReports";
            this.Text = "frmReports";
            this.grpReportSelection.ResumeLayout(false);
            this.grpReportSelection.PerformLayout();
            this.grpPreview.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpReportSelection;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.RichTextBox rtbReportDisplay;
    }
}