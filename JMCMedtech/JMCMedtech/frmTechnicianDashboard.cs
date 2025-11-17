using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmTechnicianDashboard : Form
    {
        private UserSession Session;

        public frmTechnicianDashboard(UserSession session)
        {
            Session = session;
            InitializeComponent();
            UpdateStatusBar();
            LoadFlagged();
        }

        private void UpdateStatusBar()
        {
            lblStatusBar.Text = $"Logged in: {Session.FullName} | Role: {Session.RoleName}";
        }

        private void LoadFlagged()
        {
            var sql = @"SELECT EquipmentID, AssetName, SerialNumber, CurrentLocation, Status, 
                        LastMaintenanceDate, NextMaintenanceDate 
                        FROM dbo.Equipment 
                        WHERE Status IN ('Maintenance Due','Under Repair')";
            var dt = DBHelper.ExecuteSelect(sql);
            dgvFlagged.DataSource = dt;
        }

        private void BtnUpdateMaintenance_Click(object sender, EventArgs e)
        {
            if (dgvFlagged.CurrentRow == null)
            {
                MessageBox.Show("Select equipment to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var eqId = Convert.ToInt32(dgvFlagged.CurrentRow.Cells["EquipmentID"].Value);

            var frm = new Form
            {
                Text = "Update Maintenance",
                Width = 400,
                Height = 300,
                StartPosition = FormStartPosition.CenterParent
            };

            var dtpLast = new DateTimePicker
            {
                Left = 20,
                Top = 20,
                Width = 320,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm"
            };

            var lblLast = new Label
            {
                Text = "Last Maintenance Date:",
                Left = 20,
                Top = 0,
                Width = 200
            };

            var dtpNext = new DateTimePicker
            {
                Left = 20,
                Top = 80,
                Width = 320,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "yyyy-MM-dd HH:mm"
            };

            var lblNext = new Label
            {
                Text = "Next Maintenance Date:",
                Left = 20,
                Top = 60,
                Width = 200
            };

            var cbStatus = new ComboBox
            {
                Left = 20,
                Top = 140,
                Width = 320,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbStatus.Items.AddRange(new string[] { "Available", "In-Use", "Under Repair", "Maintenance Due" });
            cbStatus.SelectedIndex = 0;

            var lblStatus = new Label
            {
                Text = "Status:",
                Left = 20,
                Top = 120,
                Width = 200
            };

            var btnOk = new Button
            {
                Text = "Save",
                Left = 80,
                Top = 200,
                Width = 100
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Left = 200,
                Top = 200,
                Width = 100
            };

            btnOk.Click += (s, ev) =>
            {
                var last = dtpLast.Value;
                var next = dtpNext.Value;
                var status = cbStatus.SelectedItem.ToString();

                try
                {
                    var sql = @"UPDATE dbo.Equipment 
                                SET LastMaintenanceDate = @last, NextMaintenanceDate = @next, Status = @status 
                                WHERE EquipmentID = @id";
                    DBHelper.ExecuteNonQuery(sql,
                        new SqlParameter("@last", last),
                        new SqlParameter("@next", next),
                        new SqlParameter("@status", status),
                        new SqlParameter("@id", eqId)
                    );

                    var insert = @"INSERT INTO dbo.TransactionLogs (EquipmentID, UserID, CheckOutDate, Purpose, TransactionType)
                                   VALUES (@eq, @user, @date, @purpose, @type)";
                    DBHelper.ExecuteNonQuery(insert,
                        new SqlParameter("@eq", eqId),
                        new SqlParameter("@user", Session.UserId),
                        new SqlParameter("@date", DateTime.Now),
                        new SqlParameter("@purpose", "Maintenance performed"),
                        new SqlParameter("@type", "Maintenance")
                    );

                    MessageBox.Show("Maintenance updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    frm.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating maintenance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancel.Click += (s, ev) => frm.DialogResult = DialogResult.Cancel;

            frm.Controls.AddRange(new Control[] { lblLast, dtpLast, lblNext, dtpNext, lblStatus, cbStatus, btnOk, btnCancel });

            if (frm.ShowDialog() == DialogResult.OK)
                LoadFlagged();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadFlagged();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}