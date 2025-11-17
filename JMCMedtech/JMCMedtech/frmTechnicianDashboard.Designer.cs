namespace JMCMedtech
{
    partial class frmTechnicianDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView dgvFlagged;
        private System.Windows.Forms.Button btnUpdateMaintenance;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblStatusBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.dgvFlagged = new System.Windows.Forms.DataGridView();
            this.btnUpdateMaintenance = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblStatusBar = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlagged)).BeginInit();
            this.SuspendLayout();

            // panelSidebar
            this.panelSidebar.BackColor = System.Drawing.ColorTranslator.FromHtml("#2C3E50");
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 700);
            this.panelSidebar.TabIndex = 0;

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.ColorTranslator.FromHtml("#3498DB");
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(220, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(980, 70);
            this.panelHeader.TabIndex = 1;

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(20, 22);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(190, 21);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Technician Dashboard";

            // dgvFlagged
            this.dgvFlagged.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFlagged.Location = new System.Drawing.Point(240, 100);
            this.dgvFlagged.Name = "dgvFlagged";
            this.dgvFlagged.ReadOnly = true;
            this.dgvFlagged.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFlagged.Size = new System.Drawing.Size(880, 420);
            this.dgvFlagged.TabIndex = 2;

            // btnUpdateMaintenance
            this.btnUpdateMaintenance.BackColor = System.Drawing.ColorTranslator.FromHtml("#27AE60");
            this.btnUpdateMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMaintenance.Location = new System.Drawing.Point(240, 540);
            this.btnUpdateMaintenance.Name = "btnUpdateMaintenance";
            this.btnUpdateMaintenance.Size = new System.Drawing.Size(220, 40);
            this.btnUpdateMaintenance.TabIndex = 3;
            this.btnUpdateMaintenance.Text = "Update Maintenance";
            this.btnUpdateMaintenance.UseVisualStyleBackColor = false;
            this.btnUpdateMaintenance.Click += new System.EventHandler(this.BtnUpdateMaintenance_Click);

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.ColorTranslator.FromHtml("#3498DB");
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(480, 540);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 40);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.ColorTranslator.FromHtml("#2C3E50");
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(640, 540);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 40);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);

            // lblStatusBar
            this.lblStatusBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBar.Location = new System.Drawing.Point(240, 600);
            this.lblStatusBar.Name = "lblStatusBar";
            this.lblStatusBar.Size = new System.Drawing.Size(880, 30);
            this.lblStatusBar.TabIndex = 6;

            // frmTechnicianDashboard
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#ECF0F1");
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.lblStatusBar);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnUpdateMaintenance);
            this.Controls.Add(this.dgvFlagged);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Name = "frmTechnicianDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Technician Dashboard - JMC Medtech";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFlagged)).EndInit();
            this.ResumeLayout(false);
        }
    }
}