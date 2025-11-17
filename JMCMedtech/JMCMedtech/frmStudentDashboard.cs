using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmStudentDashboard : Form
    {
        private UserSession Session;

        public frmStudentDashboard(UserSession session)
        {
            Session = session;
            InitializeComponent();
            UpdateStatusBar();
            LoadAvailable();
        }

        private void UpdateStatusBar()
        {
            lblStatusBar.Text = $"Logged in: {Session.FullName} | Role: {Session.RoleName}";
        }

        private void LoadAvailable()
        {
            var sql = "SELECT EquipmentID, AssetName, SerialNumber, CurrentLocation, Status FROM dbo.Equipment WHERE Status = 'Available'";
            var dt = DBHelper.ExecuteSelect(sql);
            dgvAvailable.DataSource = dt;
        }

        private void BtnRequest_Click(object sender, EventArgs e)
        {
            if (dgvAvailable.CurrentRow == null)
            {
                MessageBox.Show("Select equipment to request.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var equipmentId = Convert.ToInt32(dgvAvailable.CurrentRow.Cells["EquipmentID"].Value);

            try
            {
                var sql = @"INSERT INTO dbo.TransactionLogs (EquipmentID, UserID, CheckOutDate, Purpose, TransactionType)
                            VALUES (@eq, @user, @date, @purpose, @type)";
                DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@eq", equipmentId),
                    new SqlParameter("@user", Session.UserId),
                    new SqlParameter("@date", DateTime.Now),
                    new SqlParameter("@purpose", "Reservation request"),
                    new SqlParameter("@type", "CheckOut")
                );

                MessageBox.Show("Reservation request submitted.", "Requested", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting request: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            var dt = DBHelper.ExecuteSelect(
                @"SELECT t.TransactionID, e.AssetName, t.CheckOutDate, t.ActualCheckInDate, t.Purpose, t.TransactionType 
                  FROM dbo.TransactionLogs t 
                  INNER JOIN dbo.Equipment e ON t.EquipmentID = e.EquipmentID 
                  WHERE t.UserID = @uid 
                  ORDER BY t.CheckOutDate DESC",
                new SqlParameter("@uid", Session.UserId));

            var frm = new Form
            {
                Text = "My Reservation History",
                Width = 800,
                Height = 500,
                StartPosition = FormStartPosition.CenterParent
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                DataSource = dt,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            frm.Controls.Add(dgv);
            frm.ShowDialog();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAvailable();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}