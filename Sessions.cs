using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Sessions : Form
    {
        public Sessions()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Sessions_Load(object sender, EventArgs e)
        {
            dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSessions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSessions.MultiSelect = false;
        }

        // ADD SESSION
        private void btnAddSession_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"INSERT INTO Sessions
                                     (SessionID, Title, SpeakerName, StartTime, EndTime, EventID)
                                     VALUES
                                     (:SessionID, :Title, :SpeakerName, :StartTime, :EndTime, :EventID)";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":SessionID", Convert.ToInt32(txtSessionID.Text));
                    cmd.Parameters.Add(":Title", txtTitle.Text);
                    cmd.Parameters.Add(":SpeakerName", txtSpeakerName.Text);
                    cmd.Parameters.Add(":StartTime", txtStartTime.Text);
                    cmd.Parameters.Add(":EndTime", txtEndTime.Text);
                    cmd.Parameters.Add(":EventID", Convert.ToInt32(txtEventID.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Session Added Successfully!");

                    btnLoadSessions_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        // LOAD SESSIONS
        private void btnLoadSessions_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM Sessions";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvSessions.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        // UPDATE SESSION
        private void btnUpdateSession_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"UPDATE Sessions
                                     SET Title = :Title,
                                         SpeakerName = :SpeakerName,
                                         StartTime = :StartTime,
                                         EndTime = :EndTime,
                                         EventID = :EventID
                                     WHERE SessionID = :SessionID";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":Title", txtTitle.Text);
                    cmd.Parameters.Add(":SpeakerName", txtSpeakerName.Text);
                    cmd.Parameters.Add(":StartTime", txtStartTime.Text);
                    cmd.Parameters.Add(":EndTime", txtEndTime.Text);
                    cmd.Parameters.Add(":EventID", Convert.ToInt32(txtEventID.Text));
                    cmd.Parameters.Add(":SessionID", Convert.ToInt32(txtSessionID.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Session Updated Successfully!");

                    btnLoadSessions_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        // DELETE SESSION
        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    // Delete child records from Attends first
                    string query1 = "DELETE FROM Attends WHERE SessionID = :SessionID";
                    OracleCommand cmd1 = new OracleCommand(query1, conn);
                    cmd1.Parameters.Add(":SessionID", Convert.ToInt32(txtSessionID.Text));
                    cmd1.ExecuteNonQuery();

                    // Delete Session
                    string query2 = "DELETE FROM Sessions WHERE SessionID = :SessionID";
                    OracleCommand cmd2 = new OracleCommand(query2, conn);
                    cmd2.Parameters.Add(":SessionID", Convert.ToInt32(txtSessionID.Text));
                    cmd2.ExecuteNonQuery();

                    MessageBox.Show("Session Deleted Successfully!");

                    btnLoadSessions_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        // DATAGRID CLICK AUTO-FILL
        private void dgvSessions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSessions.Rows[e.RowIndex];

                txtSessionID.Text = row.Cells["SESSIONID"].Value.ToString();
                txtTitle.Text = row.Cells["TITLE"].Value.ToString();
                txtSpeakerName.Text = row.Cells["SPEAKERNAME"].Value.ToString();
                txtStartTime.Text = row.Cells["STARTTIME"].Value.ToString();
                txtEndTime.Text = row.Cells["ENDTIME"].Value.ToString();
                txtEventID.Text = row.Cells["EVENTID"].Value.ToString();
            }
        }
    }
}