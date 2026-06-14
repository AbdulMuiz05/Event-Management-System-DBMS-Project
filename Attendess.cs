using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Attendess : Form
    {
        // Auto-refresh starts only after first manual Load
        private bool hasLoadedOnce = false;

        public Attendess()
        {
            InitializeComponent();
        }

        // ---------- FORM LOAD ----------
        private void Attendess_Load(object sender, EventArgs e)
        {
            dgvAttendees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAttendees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAttendees.MultiSelect = false;
        }

        // ---------- COMMON LOAD ----------
        private void LoadAttendees()
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM Attendee";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvAttendees.DataSource = dt;
                    dgvAttendees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Once user manually loads first time
                    hasLoadedOnce = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        // ---------- ADD ATTENDEE ----------
        private void btnAddAttendee_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAttendeeID.Text == "" || txtName.Text == "" || txtEmail.Text == "" || txtPhone.Text == "")
                {
                    MessageBox.Show("Please fill all fields.");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string checkQuery = "SELECT COUNT(*) FROM Attendee WHERE AttendeeID = :AttendeeID";
                    OracleCommand checkCmd = new OracleCommand(checkQuery, conn);
                    checkCmd.Parameters.Add(":AttendeeID", Convert.ToInt32(txtAttendeeID.Text));

                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Attendee ID already exists. Use a different ID.");
                        return;
                    }

                    string insertQuery = @"INSERT INTO Attendee
                                           (AttendeeID, Name, Email, Phone)
                                           VALUES
                                           (:AttendeeID, :Name, :Email, :Phone)";

                    OracleCommand cmd = new OracleCommand(insertQuery, conn);

                    cmd.Parameters.Add(":AttendeeID", Convert.ToInt32(txtAttendeeID.Text));
                    cmd.Parameters.Add(":Name", txtName.Text.Trim());
                    cmd.Parameters.Add(":Email", txtEmail.Text.Trim());
                    cmd.Parameters.Add(":Phone", txtPhone.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();

                    OracleCommand commitCmd = new OracleCommand("COMMIT", conn);
                    commitCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Attendee Added Successfully!");

                        txtAttendeeID.Clear();
                        txtName.Clear();
                        txtEmail.Clear();
                        txtPhone.Clear();

                        if (hasLoadedOnce)
                            LoadAttendees();
                    }
                    else
                    {
                        MessageBox.Show("Insert Failed.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        // ---------- LOAD ATTENDEES ----------
        private void btnLoadAttendees_Click(object sender, EventArgs e)
        {
            LoadAttendees();
        }

        // ---------- DELETE ATTENDEE ----------
        private void btnDeleteAttendee_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAttendeeID.Text == "")
                {
                    MessageBox.Show("Enter Attendee ID to delete.");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string query1 = "DELETE FROM Attends WHERE AttendeeID = :AttendeeID";
                    OracleCommand cmd1 = new OracleCommand(query1, conn);
                    cmd1.Parameters.Add(":AttendeeID", txtAttendeeID.Text);
                    cmd1.ExecuteNonQuery();

                    string query2 = "DELETE FROM Ticket WHERE AttendeeID = :AttendeeID";
                    OracleCommand cmd2 = new OracleCommand(query2, conn);
                    cmd2.Parameters.Add(":AttendeeID", txtAttendeeID.Text);
                    cmd2.ExecuteNonQuery();

                    string query3 = "DELETE FROM Attendee WHERE AttendeeID = :AttendeeID";
                    OracleCommand cmd3 = new OracleCommand(query3, conn);
                    cmd3.Parameters.Add(":AttendeeID", txtAttendeeID.Text);

                    int rows = cmd3.ExecuteNonQuery();

                    OracleCommand commitCmd = new OracleCommand("COMMIT", conn);
                    commitCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Attendee Deleted Successfully!");

                        txtAttendeeID.Clear();
                        txtName.Clear();
                        txtEmail.Clear();
                        txtPhone.Clear();

                        if (hasLoadedOnce)
                            LoadAttendees();
                    }
                    else
                    {
                        MessageBox.Show("No attendee found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        // ---------- UPDATE ATTENDEE ----------
        private void btnUpdateAttendee_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtAttendeeID.Text == "")
                {
                    MessageBox.Show("Enter Attendee ID to update.");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"UPDATE Attendee
                                     SET Name = :Name,
                                         Email = :Email,
                                         Phone = :Phone
                                     WHERE AttendeeID = :AttendeeID";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":Name", txtName.Text);
                    cmd.Parameters.Add(":Email", txtEmail.Text);
                    cmd.Parameters.Add(":Phone", txtPhone.Text);
                    cmd.Parameters.Add(":AttendeeID", txtAttendeeID.Text);

                    int rows = cmd.ExecuteNonQuery();

                    OracleCommand commitCmd = new OracleCommand("COMMIT", conn);
                    commitCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Attendee Updated Successfully!");

                        txtAttendeeID.Clear();
                        txtName.Clear();
                        txtEmail.Clear();
                        txtPhone.Clear();

                        if (hasLoadedOnce)
                            LoadAttendees();
                    }
                    else
                    {
                        MessageBox.Show("No attendee found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        // ---------- DATAGRID CLICK ----------
        private void dgvAttendees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAttendees.Rows[e.RowIndex];

                txtAttendeeID.Text = row.Cells["ATTENDEEID"].Value.ToString();
                txtName.Text = row.Cells["NAME"].Value.ToString();
                txtEmail.Text = row.Cells["EMAIL"].Value.ToString();
                txtPhone.Text = row.Cells["PHONE"].Value.ToString();
            }
        }

        private void Attendess_Load_1(object sender, EventArgs e)
        {
        }
    }
}