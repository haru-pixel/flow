using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmAdminDashboard : Form
    {
        private UserSession Session;

        public frmAdminDashboard(UserSession session)
        {
            Session = session;
            InitializeComponent();
            UpdateStatusBar();
            LoadUsers();
        }

        private void UpdateStatusBar()
        {
            lblStatusBar.Text = $"Logged in: {Session.FullName} | Role: {Session.RoleName}";
        }

        private void LoadUsers()
        {
            var sql = @"SELECT u.UserId, r.RoleName, u.FirstName, u.LastName, u.EmployeeID_StudentID 
                        FROM dbo.Users u
                        INNER JOIN dbo.UserRoles r ON u.UserTypeID = r.UserTypeID";
            var dt = DBHelper.ExecuteSelect(sql);
            dgvUsers.DataSource = dt;
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            var form = new frmAddEditUser();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
            }
        }

        private void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
            var emp = dgvUsers.CurrentRow.Cells["EmployeeID_StudentID"].Value.ToString();

            if (MessageBox.Show($"Delete user {emp}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    var sql = "DELETE FROM dbo.Users WHERE UserId = @id";
                    DBHelper.ExecuteNonQuery(sql, new SqlParameter("@id", id));
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}