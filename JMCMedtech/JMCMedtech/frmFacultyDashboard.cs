using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmFacultyDashboard : Form
    {
        private UserSession Session;
        private Timer maintenanceTimer;

        public frmFacultyDashboard(UserSession session)
        {
            Session = session;
            InitializeComponent();
            UpdateStatusBar();
            LoadEquipment();
            StartMaintenanceTimer();
        }

        private void UpdateStatusBar()
        {
            lblStatusBar.Text = $"Logged in: {Session.FullName} | Role: {Session.RoleName}";
        }

        private void LoadEquipment()
        {
            var sql = "SELECT EquipmentID, AssetName, SerialNumber, CurrentLocation, Status, LastMaintenanceDate, NextMaintenanceDate FROM dbo.Equipment";
            var dt = DBHelper.ExecuteSelect(sql);
            dgvEquipment.DataSource = dt;
        }

        private void BtnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("Select equipment first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var equipmentId = Convert.ToInt32(dgvEquipment.CurrentRow.Cells["EquipmentID"].Value);
            var status = dgvEquipment.CurrentRow.Cells["Status"].Value.ToString();

            if (status != "Available")
            {
                MessageBox.Show("Equipment is not available for checkout.", "Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sqlUpdate = "UPDATE dbo.Equipment SET Status = @status WHERE EquipmentID = @id";
                DBHelper.ExecuteNonQuery(sqlUpdate, new SqlParameter("@status", "In-Use"), new SqlParameter("@id", equipmentId));

                var sqlInsert = @"INSERT INTO dbo.TransactionLogs (EquipmentID, UserID, CheckOutDate, Purpose, TransactionType) 
                                  VALUES (@eq, @user, @co, @purpose, @tt)";
                DBHelper.ExecuteNonQuery(sqlInsert,
                    new SqlParameter("@eq", equipmentId),
                    new SqlParameter("@user", Session.UserId),
                    new SqlParameter("@co", DateTime.Now),
                    new SqlParameter("@purpose", "Checked out by faculty"),
                    new SqlParameter("@tt", "CheckOut")
                );

                MessageBox.Show("Equipment checked out.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipment();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking out equipment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckIn_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("Select equipment first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var equipmentId = Convert.ToInt32(dgvEquipment.CurrentRow.Cells["EquipmentID"].Value);

            try
            {
                var sqlUpdate = "UPDATE dbo.Equipment SET Status = @status WHERE EquipmentID = @id";
                DBHelper.ExecuteNonQuery(sqlUpdate, new SqlParameter("@status", "Available"), new SqlParameter("@id", equipmentId));

                var sqlUpdateTrans = @"UPDATE dbo.TransactionLogs 
                                       SET ActualCheckInDate = @inDate, TransactionType = 'CheckIn' 
                                       WHERE EquipmentID = @eq AND ActualCheckInDate IS NULL AND TransactionType = 'CheckOut'";
                DBHelper.ExecuteNonQuery(sqlUpdateTrans, new SqlParameter("@inDate", DateTime.Now), new SqlParameter("@eq", equipmentId));

                MessageBox.Show("Equipment checked in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipment();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking in equipment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMarkBroken_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.CurrentRow == null)
            {
                MessageBox.Show("Select equipment first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var equipmentId = Convert.ToInt32(dgvEquipment.CurrentRow.Cells["EquipmentID"].Value);

            try
            {
                var sqlUpdate = "UPDATE dbo.Equipment SET Status = @status WHERE EquipmentID = @id";
                DBHelper.ExecuteNonQuery(sqlUpdate, new SqlParameter("@status", "Under Repair"), new SqlParameter("@id", equipmentId));

                var sqlInsert = @"INSERT INTO dbo.TransactionLogs (EquipmentID, UserID, CheckOutDate, Purpose, TransactionType)
                                  VALUES (@eq, @user, @date, @purpose, @type)";
                DBHelper.ExecuteNonQuery(sqlInsert,
                    new SqlParameter("@eq", equipmentId),
                    new SqlParameter("@user", Session.UserId),
                    new SqlParameter("@date", DateTime.Now),
                    new SqlParameter("@purpose", "Marked under repair"),
                    new SqlParameter("@type", "Repair")
                );

                MessageBox.Show("Equipment marked under repair. Technicians will be notified.", "Marked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEquipment();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error marking equipment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StartMaintenanceTimer()
        {
            maintenanceTimer = new Timer();
            maintenanceTimer.Interval = 300000; // 5 minutes
            maintenanceTimer.Tick += MaintenanceTimer_Tick;
            maintenanceTimer.Start();
            CheckMaintenanceDue();
        }

        private void MaintenanceTimer_Tick(object sender, EventArgs e)
        {
            CheckMaintenanceDue();
        }

        private void CheckMaintenanceDue()
        {
            var sql = "SELECT EquipmentID, AssetName, NextMaintenanceDate FROM dbo.Equipment WHERE NextMaintenanceDate IS NOT NULL AND NextMaintenanceDate <= @now";
            var dt = DBHelper.ExecuteSelect(sql, new SqlParameter("@now", DateTime.Now));

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow r in dt.Rows)
                {
                    var id = (int)r["EquipmentID"];
                    DBHelper.ExecuteNonQuery("UPDATE dbo.Equipment SET Status = @s WHERE EquipmentID = @id",
                        new SqlParameter("@s", "Maintenance Due"),
                        new SqlParameter("@id", id));
                }
                OnMaintenanceDue(dt);
            }

            LoadEquipment();
        }

        private void OnMaintenanceDue(DataTable flaggedEquipment)
        {
            MessageBox.Show($"There are {flaggedEquipment.Rows.Count} equipment(s) due for maintenance.", "Maintenance Due", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            lblStatusBar.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadEquipment();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}