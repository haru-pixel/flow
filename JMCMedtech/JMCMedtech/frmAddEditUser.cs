using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace JMCMedtech
{
    public partial class frmAddEditUser : Form
    {
        public frmAddEditUser()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            var dt = DBHelper.ExecuteSelect("SELECT UserTypeID, RoleName FROM dbo.UserRoles");
            cbRole.DataSource = dt;
            cbRole.DisplayMember = "RoleName";
            cbRole.ValueMember = "UserTypeID";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirst.Text) ||
                string.IsNullOrWhiteSpace(txtLast.Text) ||
                string.IsNullOrWhiteSpace(txtEmp.Text) ||
                cbRole.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please complete all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hashed = DBHelper.ComputeSha256Hash(txtPassword.Text.Trim());

            var sql = @"INSERT INTO dbo.Users (UserTypeID, FirstName, LastName, EmployeeID_StudentID, PasswordHash)
                        VALUES (@role, @fn, @ln, @emp, @pwd)";

            try
            {
                DBHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@role", cbRole.SelectedValue),
                    new SqlParameter("@fn", txtFirst.Text.Trim()),
                    new SqlParameter("@ln", txtLast.Text.Trim()),
                    new SqlParameter("@emp", txtEmp.Text.Trim()),
                    new SqlParameter("@pwd", hashed)
                );

                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}