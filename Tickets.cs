using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Tickets : Form
    {
        public Tickets()
        {
            InitializeComponent();
        }

        private void Tickets_Load(object sender, EventArgs e)
        {
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.MultiSelect = false;
        }

        private void btnAddTicket_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"INSERT INTO Ticket
                                    (TicketID, Price, Type, Status, PurchaseDate, AttendeeID, EventID)
                                    VALUES
                                    (:TicketID, :Price, :Type, :Status, :PurchaseDate, :AttendeeID, :EventID)";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":TicketID", Convert.ToInt32(txtTicketID.Text));
                    cmd.Parameters.Add(":Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.Add(":Type", cmbType.Text);
                    cmd.Parameters.Add(":Status", cmbStatus.Text);
                    cmd.Parameters.Add(":PurchaseDate", dtpPurchaseDate.Value);
                    cmd.Parameters.Add(":AttendeeID", Convert.ToInt32(txtAttendeeID.Text));
                    cmd.Parameters.Add(":EventID", Convert.ToInt32(txtEventID.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ticket Added Successfully!");
                    btnLoadTickets_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        private void btnLoadTickets_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM Ticket";
                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTickets.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void btnUpdateTicket_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"UPDATE Ticket
                                     SET Price = :Price,
                                         Type = :Type,
                                         Status = :Status
                                     WHERE TicketID = :TicketID";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":Price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.Add(":Type", cmbType.Text);
                    cmd.Parameters.Add(":Status", cmbStatus.Text);
                    cmd.Parameters.Add(":TicketID", Convert.ToInt32(txtTicketID.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ticket Updated Successfully!");
                    btnLoadTickets_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        private void btnDeleteTicket_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "DELETE FROM Ticket WHERE TicketID = :TicketID";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":TicketID", Convert.ToInt32(txtTicketID.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ticket Deleted Successfully!");
                    btnLoadTickets_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        private void dgvTickets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTickets.Rows[e.RowIndex];

                txtTicketID.Text = row.Cells["TICKETID"].Value.ToString();
                txtPrice.Text = row.Cells["PRICE"].Value.ToString();
                cmbType.Text = row.Cells["TYPE"].Value.ToString();
                cmbStatus.Text = row.Cells["STATUS"].Value.ToString();
                dtpPurchaseDate.Value = Convert.ToDateTime(row.Cells["PURCHASEDATE"].Value);
                txtAttendeeID.Text = row.Cells["ATTENDEEID"].Value.ToString();
                txtEventID.Text = row.Cells["EVENTID"].Value.ToString();
            }
        }
    }
}