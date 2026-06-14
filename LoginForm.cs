using Oracle.ManagedDataAccess.Client;
using System;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT COUNT(*)
                                     FROM Users
                                     WHERE Username = :Username
                                     AND Password = :Password";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":Username", txtUsername.Text.Trim());
                    cmd.Parameters.Add(":Password", txtPassword.Text.Trim());

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login Successful!");

                        MainDashBoard dashboard = new MainDashBoard();
                        dashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
        }
    }
}