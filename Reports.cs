using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Reports : Form
    {
        public Reports()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Reports_Load(object sender, EventArgs e)
        {
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.MultiSelect = false;
        }

        // EVENT DETAILS VIEW
        private void btnEventDetails_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM vw_EventDetails";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Event Details Error: " + ex.Message);
            }
        }

        // TICKET SALES VIEW
        private void btnTicketSales_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM vw_TicketSales";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ticket Sales Error: " + ex.Message);
            }
        }

        // VIP ATTENDEES SUBQUERY
        private void btnVIPAttendees_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT Name, Email, Phone
                                     FROM Attendee
                                     WHERE AttendeeID IN
                                     (
                                         SELECT AttendeeID
                                         FROM Ticket
                                         WHERE Type = 'VIP'
                                     )";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("VIP Attendees Error: " + ex.Message);
            }
        }

        // SESSION SUMMARY JOIN
        private void btnSessionSummary_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT s.Title,
                                            s.SpeakerName,
                                            COUNT(a.AttendeeID) AS TotalAttendees
                                     FROM Sessions s
                                     LEFT JOIN Attends a
                                     ON s.SessionID = a.SessionID
                                     GROUP BY s.Title, s.SpeakerName";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Session Summary Error: " + ex.Message);
            }
        }

        // FULL DATABASE REPORT
        private void btnFullReport_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"SELECT e.EventID,
                                            e.Title AS EventTitle,
                                            v.Name AS Venue,
                                            o.Name AS Organizer,
                                            COUNT(t.TicketID) AS TotalTickets
                                     FROM Event e
                                     JOIN Venue v ON e.VenueID = v.VenueID
                                     JOIN Organizer o ON e.OrganizerID = o.OrganizerID
                                     LEFT JOIN Ticket t ON e.EventID = t.EventID
                                     GROUP BY e.EventID, e.Title, v.Name, o.Name";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Full Report Error: " + ex.Message);
            }
        }
    }
}