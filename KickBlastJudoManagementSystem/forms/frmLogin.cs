using System;
using System.Windows.Forms;
using KickBlastJudoManagementSystem.BusinessLogic;

namespace KickBlastJudoManagementSystem.forms
{
    public partial class frmLogin : Form
    {
        // Instantiating our dedicated business validation service
        private readonly LoginService _loginService = new LoginService();

        public frmLogin()
        {
            InitializeComponent();

            // Programmatically assign explicit event handlers matching your exact UI layout
            this.Load += new EventHandler(frmLogin_Load);
            this.btnLogin.Click += new EventHandler(btnLogin_Click);
            this.btnClear.Click += new EventHandler(btnClear_Click);

            // CENTRALIZED SAFE WIRE-UP: Automatically scans layout structure to bind your CheckBox
            SafelyWireUpPasswordToggle(this);
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        /// <summary>
        /// Scans control stream recursively to safely hook password visibility check boxes by text or name signatures.
        /// </summary>
        private void SafelyWireUpPasswordToggle(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is CheckBox)
                {
                    string nameLower = ctrl.Name.ToLower();
                    string textLower = ctrl.Text.ToLower();

                    if (nameLower.Contains("show") || nameLower.Contains("password") || nameLower.Contains("checkbox1") || textLower.Contains("show"))
                    {
                        ((CheckBox)ctrl).CheckedChanged -= new EventHandler(chkShowPassword_CheckedChanged);
                        ((CheckBox)ctrl).CheckedChanged += new EventHandler(chkShowPassword_CheckedChanged);
                    }
                }

                if (ctrl.HasChildren)
                {
                    SafelyWireUpPasswordToggle(ctrl);
                }
            }
        }

        /// <summary>
        /// Routes credential checking directly to the secure business runtime logic layer.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Validate fields format using business rules engine
            if (!_loginService.ValidateFields(username, password)) return;

            // Execute database session verification pipeline
            bool loginSuccessful = _loginService.Login(username, password);

            if (loginSuccessful)
            {
                this.Hide();

                // Launch a fresh unified dashboard workspace layout window context
                frmDashboard dashboard = new frmDashboard();
                dashboard.Show();
            }
            else
            {
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is CheckBox currentCheckBox)
            {
                txtPassword.UseSystemPasswordChar = !currentCheckBox.Checked;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetFormFields();
        }

        private void ResetFormFields()
        {
            _loginService.ClearFields(txtUsername, txtPassword);
            txtPassword.UseSystemPasswordChar = true;

            ResetCheckBoxState(this);

            txtUsername.Focus();
        }

        private void ResetCheckBoxState(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is CheckBox)
                {
                    string nameLower = ctrl.Name.ToLower();
                    if (nameLower.Contains("show") || nameLower.Contains("password") || nameLower.Contains("checkbox1"))
                    {
                        ((CheckBox)ctrl).Checked = false;
                    }
                }
                if (ctrl.HasChildren) ResetCheckBoxState(ctrl);
            }
        }

        // --- Fallback handling loops protecting designer file mirror traces ---
        private void chkShowPassword_CheckedChanged_1(object sender, EventArgs e)
        {
            chkShowPassword_CheckedChanged(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            chkShowPassword_CheckedChanged(sender, e);
        }

        private void lblAthlete_Click(object sender, EventArgs e) { }
        private void lblLoginTitle_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }

        // --- DESIGNER PLACEHOLDER METODS (Resolves Error CS1061 for pnlContent) ---
        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
            // Empty placeholder to clear compiler error CS1061 cleanly
        }
    }
}