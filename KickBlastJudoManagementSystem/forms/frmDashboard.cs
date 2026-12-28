using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KickBlastJudoManagementSystem; // Resolves the root namespace mapping for frmAthleteManagement

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmDashboard : Form
    {
        private bool _isInitialized = false;

        // ============================================================================
        // NATIVE WINDOW ANIMATION ENGINE (Windows API for Smooth Transitions)
        // ============================================================================
        [DllImport("user32.dll")]
        private static extern bool AnimateWindow(IntPtr hWnd, int time, int flags);

        private const int AW_ACTIVATE = 0x00020000;
        private const int AW_BLEND = 0x00080000;

        public frmDashboard()
        {
            InitializeComponent();

            // Guard workspace boundaries by locking dashboard core configurations
            if (pnlWorkspace != null)
            {
                pnlWorkspace.AutoScroll = false; // Strictly prevent parent level scroll leakage
                pnlWorkspace.Dock = DockStyle.Fill;
            }

            this.Load += new EventHandler(frmDashboard_Load);
            InitializeSidebarNavigationRouting();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            if (!_isInitialized)
            {
                DisplayWelcomeMessage();
                _isInitialized = true;
            }
        }

        private void InitializeSidebarNavigationRouting()
        {
            // Fixed keys to precisely match your actual sidebar button names
            RegisterActionIfControlExists("btnAthleteMgmt", btnAthleteManagement_Click);
            RegisterActionIfControlExists("btnTrainingPlans", btnTrainingPlans_Click);
            RegisterActionIfControlExists("btnWeightCats", btnWeightCategories_Click);
            RegisterActionIfControlExists("btnCoaching", btnCoaching_Click);
            RegisterActionIfControlExists("btnCompetitions", btnCompetitions_Click);
            RegisterActionIfControlExists("btnCompetitionEntry", btnCompetitionEntry_Click);
            RegisterActionIfControlExists("btnFeeCalculation", btnFeeCalculation_Click);
            RegisterActionIfControlExists("btnFeeSummary", btnFeeSummary_Click);
            RegisterActionIfControlExists("btnReports", btnReports_Click);
            RegisterActionIfControlExists("btnLogout", btnLogout_Click);
        }

        private void RegisterActionIfControlExists(string controlKey, EventHandler clickHandler)
        {
            Control[] discoveredControls = this.Controls.Find(controlKey, true);
            if (discoveredControls != null && discoveredControls.Length > 0)
            {
                foreach (Control ctrl in discoveredControls)
                {
                    ctrl.Click -= clickHandler;
                    ctrl.Click += clickHandler;
                }
            }
        }

        // ============================================================================
        // PRODUCTION-READY CORE WORKSPACE LOADER SYSTEM
        // ============================================================================
        private void LoadFormIntoWorkspace(Form childForm)
        {
            if (childForm == null) return;

            try
            {
                // 1. Flush any active embedded form container out of memory safely
                if (pnlWorkspace.Controls.Count > 0)
                {
                    Form activeForm = pnlWorkspace.Controls[0] as Form;
                    if (activeForm != null)
                    {
                        activeForm.Close();
                        activeForm.Dispose();
                    }
                    pnlWorkspace.Controls.Clear();
                }

                // 2. Clear out accidental duplicate background graphics layout panels
                for (int i = childForm.Controls.Count - 1; i >= 0; i--)
                {
                    Control ctrl = childForm.Controls[i];
                    if (ctrl is PictureBox || (ctrl is Panel && ctrl.Name != "pnlWorkspace" && ctrl.Width < 300))
                    {
                        if (ctrl.Name.ToLower().Contains("sidebar") || ctrl.Name.ToLower().Contains("menu") || ctrl.BackgroundImage != null)
                        {
                            childForm.Controls.RemoveAt(i);
                            ctrl.Dispose();
                        }
                    }
                }

                // 3. FORCE RUNTIME LAYOUT DECOUPLING (Fixes Designer Mismatches)
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.MaximizeBox = false;
                childForm.MinimizeBox = false;
                childForm.ControlBox = false;
                childForm.SizeGripStyle = SizeGripStyle.Hide;
                childForm.WindowState = FormWindowState.Normal;

                // 4. PREVENT INHERITED AUTO-SIZING SCALING MATRIX BREAKS
                childForm.AutoSize = false;
                childForm.AutoScroll = false;
                childForm.AutoScaleMode = AutoScaleMode.None;

                // 5. SYNCHRONIZE DIMENSIONS DOCK TUNNEL
                childForm.Size = pnlWorkspace.ClientSize;
                childForm.Dock = DockStyle.Fill;

                // 6. Mount Canvas directly into layout stream
                pnlWorkspace.Controls.Add(childForm);
                pnlWorkspace.Tag = childForm;

                // Execute smooth visual blend transition
                AnimateWindow(childForm.Handle, 150, AW_ACTIVATE | AW_BLEND);

                childForm.Show();
                childForm.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error initializing layout channel inside workspace: " + ex.Message,
                                "Layout Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void btnAthleteManagement_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmAthleteManagement()); }
        public void btnCoaching_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmCoaching()); }
        public void btnCompetitionEntry_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmCompetitionEntry()); }
        public void btnCompetitions_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmCompetitions()); }
        public void btnFeeCalculation_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmFeeCalculation()); }
        public void btnFeeSummary_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmFeeSummary()); }
        public void btnReports_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmReports()); }
        public void btnTrainingPlans_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmTrainingPlans()); }
        public void btnWeightCategories_Click(object sender, EventArgs e) { LoadFormIntoWorkspace(new frmWeightCategories()); }

        public void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to securely close the active operations session and logout?",
                "Session Close confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                frmLogin login = new frmLogin();
                login.Show();
                this.Hide();
            }
        }

        private void DisplayWelcomeMessage()
        {
            MessageBox.Show(
                "Welcome to KickBlast Judo Management System",
                "System Initialized Ready", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFeeSummary_Click_1(object sender, EventArgs e)
        {
            btnFeeSummary_Click(sender, e);
        }

        private void pnlWorkspace_Paint(object sender, PaintEventArgs e) { }
    }
}