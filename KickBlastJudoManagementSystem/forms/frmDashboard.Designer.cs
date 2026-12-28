namespace KickBlastJudoManagementSystem.forms
{
    partial class frmDashboard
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnCompetitionEntry = new System.Windows.Forms.Button();
            this.btnFeeCalculation = new System.Windows.Forms.Button();
            this.btnFeeSummary = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnCompetitions = new System.Windows.Forms.Button();
            this.btnCoaching = new System.Windows.Forms.Button();
            this.btnWeightCats = new System.Windows.Forms.Button();
            this.btnTrainingPlans = new System.Windows.Forms.Button();
            this.btnAthleteMgmt = new System.Windows.Forms.Button();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlWorkspace = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Navy;
            this.pnlSidebar.Controls.Add(this.btnCompetitionEntry);
            this.pnlSidebar.Controls.Add(this.btnFeeCalculation);
            this.pnlSidebar.Controls.Add(this.btnFeeSummary);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnReports);
            this.pnlSidebar.Controls.Add(this.btnCompetitions);
            this.pnlSidebar.Controls.Add(this.btnCoaching);
            this.pnlSidebar.Controls.Add(this.btnWeightCats);
            this.pnlSidebar.Controls.Add(this.btnTrainingPlans);
            this.pnlSidebar.Controls.Add(this.btnAthleteMgmt);
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.ForeColor = System.Drawing.Color.Black;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(196, 553);
            this.pnlSidebar.TabIndex = 0;
            // 
            // btnCompetitionEntry
            // 
            this.btnCompetitionEntry.BackColor = System.Drawing.Color.White;
            this.btnCompetitionEntry.FlatAppearance.BorderSize = 0;
            this.btnCompetitionEntry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompetitionEntry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompetitionEntry.ForeColor = System.Drawing.Color.Black;
            this.btnCompetitionEntry.Location = new System.Drawing.Point(0, 300);
            this.btnCompetitionEntry.Name = "btnCompetitionEntry";
            this.btnCompetitionEntry.Size = new System.Drawing.Size(200, 40);
            this.btnCompetitionEntry.TabIndex = 10;
            this.btnCompetitionEntry.Text = "Competition Entry";
            this.btnCompetitionEntry.UseVisualStyleBackColor = false;
            // 
            // btnFeeCalculation
            // 
            this.btnFeeCalculation.BackColor = System.Drawing.Color.White;
            this.btnFeeCalculation.FlatAppearance.BorderSize = 0;
            this.btnFeeCalculation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeeCalculation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFeeCalculation.ForeColor = System.Drawing.Color.Black;
            this.btnFeeCalculation.Location = new System.Drawing.Point(0, 340);
            this.btnFeeCalculation.Name = "btnFeeCalculation";
            this.btnFeeCalculation.Size = new System.Drawing.Size(200, 40);
            this.btnFeeCalculation.TabIndex = 9;
            this.btnFeeCalculation.Text = "Fee Calculation";
            this.btnFeeCalculation.UseVisualStyleBackColor = false;
            // 
            // btnFeeSummary
            // 
            this.btnFeeSummary.BackColor = System.Drawing.Color.White;
            this.btnFeeSummary.FlatAppearance.BorderSize = 0;
            this.btnFeeSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeeSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFeeSummary.ForeColor = System.Drawing.Color.Black;
            this.btnFeeSummary.Location = new System.Drawing.Point(0, 380);
            this.btnFeeSummary.Name = "btnFeeSummary";
            this.btnFeeSummary.Size = new System.Drawing.Size(200, 40);
            this.btnFeeSummary.TabIndex = 8;
            this.btnFeeSummary.Text = "Fee Summary";
            this.btnFeeSummary.UseVisualStyleBackColor = false;
            this.btnFeeSummary.Click += new System.EventHandler(this.btnFeeSummary_Click_1);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.Crimson;
            this.btnLogout.Location = new System.Drawing.Point(0, 500);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 53);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.White;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.Black;
            this.btnReports.Location = new System.Drawing.Point(0, 420);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(200, 40);
            this.btnReports.TabIndex = 6;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // btnCompetitions
            // 
            this.btnCompetitions.BackColor = System.Drawing.Color.White;
            this.btnCompetitions.FlatAppearance.BorderSize = 0;
            this.btnCompetitions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompetitions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompetitions.ForeColor = System.Drawing.Color.Black;
            this.btnCompetitions.Location = new System.Drawing.Point(0, 260);
            this.btnCompetitions.Name = "btnCompetitions";
            this.btnCompetitions.Size = new System.Drawing.Size(200, 40);
            this.btnCompetitions.TabIndex = 5;
            this.btnCompetitions.Text = "Competitions";
            this.btnCompetitions.UseVisualStyleBackColor = false;
            // 
            // btnCoaching
            // 
            this.btnCoaching.BackColor = System.Drawing.Color.White;
            this.btnCoaching.FlatAppearance.BorderSize = 0;
            this.btnCoaching.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCoaching.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCoaching.ForeColor = System.Drawing.Color.Black;
            this.btnCoaching.Location = new System.Drawing.Point(0, 220);
            this.btnCoaching.Name = "btnCoaching";
            this.btnCoaching.Size = new System.Drawing.Size(200, 40);
            this.btnCoaching.TabIndex = 4;
            this.btnCoaching.Text = "Coaching";
            this.btnCoaching.UseVisualStyleBackColor = false;
            // 
            // btnWeightCats
            // 
            this.btnWeightCats.BackColor = System.Drawing.Color.White;
            this.btnWeightCats.FlatAppearance.BorderSize = 0;
            this.btnWeightCats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWeightCats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWeightCats.ForeColor = System.Drawing.Color.Black;
            this.btnWeightCats.Location = new System.Drawing.Point(0, 180);
            this.btnWeightCats.Name = "btnWeightCats";
            this.btnWeightCats.Size = new System.Drawing.Size(200, 40);
            this.btnWeightCats.TabIndex = 3;
            this.btnWeightCats.Text = "Weight Categories";
            this.btnWeightCats.UseVisualStyleBackColor = false;
            // 
            // btnTrainingPlans
            // 
            this.btnTrainingPlans.BackColor = System.Drawing.Color.White;
            this.btnTrainingPlans.FlatAppearance.BorderSize = 0;
            this.btnTrainingPlans.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrainingPlans.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrainingPlans.ForeColor = System.Drawing.Color.Black;
            this.btnTrainingPlans.Location = new System.Drawing.Point(0, 140);
            this.btnTrainingPlans.Name = "btnTrainingPlans";
            this.btnTrainingPlans.Size = new System.Drawing.Size(200, 40);
            this.btnTrainingPlans.TabIndex = 2;
            this.btnTrainingPlans.Text = "Training Plans";
            this.btnTrainingPlans.UseVisualStyleBackColor = false;
            // 
            // btnAthleteMgmt
            // 
            this.btnAthleteMgmt.BackColor = System.Drawing.Color.White;
            this.btnAthleteMgmt.FlatAppearance.BorderSize = 0;
            this.btnAthleteMgmt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAthleteMgmt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAthleteMgmt.ForeColor = System.Drawing.Color.Black;
            this.btnAthleteMgmt.Location = new System.Drawing.Point(0, 100);
            this.btnAthleteMgmt.Name = "btnAthleteMgmt";
            this.btnAthleteMgmt.Size = new System.Drawing.Size(200, 40);
            this.btnAthleteMgmt.TabIndex = 1;
            this.btnAthleteMgmt.Text = "Athlete Management";
            this.btnAthleteMgmt.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::KickBlastJudoManagementSystem.Properties.Resources.dslogo;
            this.picLogo.InitialImage = null;
            this.picLogo.Location = new System.Drawing.Point(0, 0);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(200, 68);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // pnlWorkspace
            // 
            this.pnlWorkspace.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkspace.Location = new System.Drawing.Point(196, 0);
            this.pnlWorkspace.Name = "pnlWorkspace";
            this.pnlWorkspace.Size = new System.Drawing.Size(686, 553);
            this.pnlWorkspace.TabIndex = 1;
            this.pnlWorkspace.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlWorkspace_Paint);
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.pnlWorkspace);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmDashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnAthleteMgmt;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Button btnCompetitionEntry;
        private System.Windows.Forms.Button btnFeeCalculation;
        private System.Windows.Forms.Button btnFeeSummary;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnCompetitions;
        private System.Windows.Forms.Button btnCoaching;
        private System.Windows.Forms.Button btnWeightCats;
        private System.Windows.Forms.Button btnTrainingPlans;
        private System.Windows.Forms.Panel pnlWorkspace;
    }
}