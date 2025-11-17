using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var empId = txtEmployeeID.Text.Trim();
            var pwd = txtPassword.Text;

            if (string.IsNullOrEmpty(empId) || string.IsNullOrEmpty(pwd))
            {
                MessageBox.Show("Enter Employee/Student ID and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pwdHash = DBHelper.ComputeSha256Hash(pwd);

            var sql = @"
                SELECT u.UserId, u.UserTypeID, u.FirstName, u.LastName, r.RoleName
                FROM dbo.Users u
                INNER JOIN dbo.UserRoles r ON u.UserTypeID = r.UserTypeID
                WHERE u.EmployeeID_StudentID = @emp AND u.PasswordHash = @pwd
            ";

            var dt = DBHelper.ExecuteSelect(sql,
                new SqlParameter("@emp", empId),
                new SqlParameter("@pwd", pwdHash)
            );

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Invalid credentials.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = dt.Rows[0];
            var session = new UserSession
            {
                UserId = Convert.ToInt32(row["UserId"]),
                UserTypeID = Convert.ToInt32(row["UserTypeID"]),
                FullName = $"{row["FirstName"]} {row["LastName"]}",
                RoleName = row["RoleName"].ToString()
            };

            // Redirect based on role
            this.Hide();
            Form next = null;
            switch (session.UserTypeID)
            {
                case 1: // Admin
                    next = new frmAdminDashboard(session);
                    break;
                case 2: // Instructor/Faculty
                    next = new frmFacultyDashboard(session);
                    break;
                case 3: // Student
                    next = new frmStudentDashboard(session);
                    break;
                case 4: // Technician
                    next = new frmTechnicianDashboard(session);
                    break;
                default:
                    MessageBox.Show("Unknown role.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Show();
                    return;
            }

            next.FormClosed += (s, args) => this.Close();
            next.Show();
        }
        
    }
    
}