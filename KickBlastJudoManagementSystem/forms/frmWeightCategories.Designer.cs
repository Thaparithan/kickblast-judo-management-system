namespace KickBlastJudoManagementSystem.forms
{
    partial class frmWeightCategories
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
            this.dgvWeightCategories = new System.Windows.Forms.DataGridView();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.grpCategoryEntry = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.numUpperBound = new System.Windows.Forms.NumericUpDown();
            this.lblUpperBound = new System.Windows.Forms.Label();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.lblCategoryName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeightCategories)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.grpCategoryEntry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUpperBound)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvWeightCategories
            // 
            this.dgvWeightCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWeightCategories.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvWeightCategories.Location = new System.Drawing.Point(10, 311);
            this.dgvWeightCategories.MultiSelect = false;
            this.dgvWeightCategories.Name = "dgvWeightCategories";
            this.dgvWeightCategories.ReadOnly = true;
            this.dgvWeightCategories.RowHeadersWidth = 51;
            this.dgvWeightCategories.RowTemplate.Height = 24;
            this.dgvWeightCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWeightCategories.Size = new System.Drawing.Size(912, 232);
            this.dgvWeightCategories.TabIndex = 18;
            // 
            // pnlContent
            // 
            this.pnlContent.BackgroundImage = global::KickBlastJudoManagementSystem.Properties.Resources.Theme;
            this.pnlContent.Controls.Add(this.grpCategoryEntry);
            this.pnlContent.Controls.Add(this.dgvWeightCategories);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(10);
            this.pnlContent.Size = new System.Drawing.Size(932, 553);
            this.pnlContent.TabIndex = 19;
            // 
            // grpCategoryEntry
            // 
            this.grpCategoryEntry.Controls.Add(this.btnDelete);
            this.grpCategoryEntry.Controls.Add(this.btnClear);
            this.grpCategoryEntry.Controls.Add(this.btnUpdate);
            this.grpCategoryEntry.Controls.Add(this.btnAdd);
            this.grpCategoryEntry.Controls.Add(this.numUpperBound);
            this.grpCategoryEntry.Controls.Add(this.lblUpperBound);
            this.grpCategoryEntry.Controls.Add(this.txtCategoryName);
            this.grpCategoryEntry.Controls.Add(this.lblCategoryName);
            this.grpCategoryEntry.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCategoryEntry.Location = new System.Drawing.Point(13, 13);
            this.grpCategoryEntry.Name = "grpCategoryEntry";
            this.grpCategoryEntry.Size = new System.Drawing.Size(906, 259);
            this.grpCategoryEntry.TabIndex = 19;
            this.grpCategoryEntry.TabStop = false;
            this.grpCategoryEntry.Text = "Weight Category Configuration";
            this.grpCategoryEntry.Enter += new System.EventHandler(this.grpCategoryEntry_Enter);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(348, 103);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 35);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "Delete Category";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(504, 103);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 35);
            this.btnClear.TabIndex = 14;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(182, 103);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(150, 35);
            this.btnUpdate.TabIndex = 13;
            this.btnUpdate.Text = "Update Category";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(21, 103);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(150, 35);
            this.btnAdd.TabIndex = 12;
            this.btnAdd.Text = "Add Category";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // numUpperBound
            // 
            this.numUpperBound.DecimalPlaces = 2;
            this.numUpperBound.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numUpperBound.Location = new System.Drawing.Point(417, 55);
            this.numUpperBound.Name = "numUpperBound";
            this.numUpperBound.Size = new System.Drawing.Size(184, 27);
            this.numUpperBound.TabIndex = 4;
            // 
            // lblUpperBound
            // 
            this.lblUpperBound.AutoSize = true;
            this.lblUpperBound.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpperBound.Location = new System.Drawing.Point(413, 35);
            this.lblUpperBound.Name = "lblUpperBound";
            this.lblUpperBound.Size = new System.Drawing.Size(120, 20);
            this.lblUpperBound.TabIndex = 3;
            this.lblUpperBound.Text = "Upper Limit (kg):";
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryName.Location = new System.Drawing.Point(44, 55);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new System.Drawing.Size(172, 30);
            this.txtCategoryName.TabIndex = 2;
            // 
            // lblCategoryName
            // 
            this.lblCategoryName.AutoSize = true;
            this.lblCategoryName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoryName.Location = new System.Drawing.Point(40, 35);
            this.lblCategoryName.Name = "lblCategoryName";
            this.lblCategoryName.Size = new System.Drawing.Size(116, 20);
            this.lblCategoryName.TabIndex = 1;
            this.lblCategoryName.Text = "Category Name:";
            // 
            // frmWeightCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(932, 553);
            this.Controls.Add(this.pnlContent);
            this.DoubleBuffered = true;
            this.Name = "frmWeightCategories";
            this.Text = "frmWeightCategories";
            ((System.ComponentModel.ISupportInitialize)(this.dgvWeightCategories)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.grpCategoryEntry.ResumeLayout(false);
            this.grpCategoryEntry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numUpperBound)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvWeightCategories;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.GroupBox grpCategoryEntry;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.NumericUpDown numUpperBound;
        private System.Windows.Forms.Label lblUpperBound;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label lblCategoryName;
    }
}