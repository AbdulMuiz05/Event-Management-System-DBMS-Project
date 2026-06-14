using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Events : Form
    {
        // This keeps track of whether user has pressed Load once
        private bool hasLoadedOnce = false;

        public Events()
        {
            InitializeComponent();

            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Upcoming");
            cmbStatus.Items.Add("Ongoing");
            cmbStatus.Items.Add("Completed");
            cmbStatus.Items.Add("Cancelled");
        }

        // ---------- FORM LOAD ----------
        private void Events_Load(object sender, EventArgs e)
        {
            dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.MultiSelect = false;
        }

        // ---------- COMMON LOAD ----------
        private void LoadEvents()
        {
            try
            {
                using (var conn = DBHelper.GetConnection())
                {
                    string query = "SELECT * FROM Event";

                    OracleDataAdapter da = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvEvents.DataSource = dt;
                    dgvEvents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvEvents.AutoResizeColumns();

                    // Once loaded manually, auto-refresh becomes active
                    hasLoadedOnce = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        // ---------- ADD EVENT ----------
        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEventID.Text == "" || txtTitle.Text == "")
                {
                    MessageBox.Show("Event ID and Title are required!");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"INSERT INTO Event 
                    (EventID, Title, Description, StartDate, EndDate, Status, VenueID, OrganizerID, SponsorID)
                    VALUES (:EventID, :Title, :Description, :StartDate, :EndDate, :Status, :VenueID, :OrganizerID, :SponsorID)";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":EventID", txtEventID.Text);
                    cmd.Parameters.Add(":Title", txtTitle.Text);
                    cmd.Parameters.Add(":Description", txtDescription.Text);
                    cmd.Parameters.Add(":StartDate", dtpStartDate.Value);
                    cmd.Parameters.Add(":EndDate", dtpEndDate.Value);
                    cmd.Parameters.Add(":Status", cmbStatus.Text);
                    cmd.Parameters.Add(":VenueID", txtVenueID.Text);
                    cmd.Parameters.Add(":OrganizerID", txtOrganizerID.Text);
                    cmd.Parameters.Add(":SponsorID", txtSponsorID.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Event Added Successfully!");
                        ClearFields();

                        // Auto-refresh only after first manual load
                        if (hasLoadedOnce)
                            LoadEvents();
                    }
                    else
                    {
                        MessageBox.Show("Event not added.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        // ---------- LOAD EVENTS ----------
        private void btnLoadEvents_Click(object sender, EventArgs e)
        {
            LoadEvents();
        }

        // ---------- DELETE EVENT ----------
        private void btnDeleteEvent_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEventID.Text == "")
                {
                    MessageBox.Show("Enter Event ID to delete.");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string query = "DELETE FROM Event WHERE EventID = :EventID";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":EventID", txtEventID.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Event Deleted Successfully!");
                        ClearFields();

                        if (hasLoadedOnce)
                            LoadEvents();
                    }
                    else
                    {
                        MessageBox.Show("No Event Found with this ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        // ---------- UPDATE EVENT ----------
        private void btnUpdateEvent_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEventID.Text == "")
                {
                    MessageBox.Show("Enter Event ID to update.");
                    return;
                }

                using (var conn = DBHelper.GetConnection())
                {
                    string query = @"UPDATE Event 
                                     SET Title = :Title,
                                         Description = :Description,
                                         StartDate = :StartDate,
                                         EndDate = :EndDate,
                                         Status = :Status,
                                         VenueID = :VenueID,
                                         OrganizerID = :OrganizerID,
                                         SponsorID = :SponsorID
                                     WHERE EventID = :EventID";

                    OracleCommand cmd = new OracleCommand(query, conn);

                    cmd.Parameters.Add(":Title", txtTitle.Text);
                    cmd.Parameters.Add(":Description", txtDescription.Text);
                    cmd.Parameters.Add(":StartDate", dtpStartDate.Value);
                    cmd.Parameters.Add(":EndDate", dtpEndDate.Value);
                    cmd.Parameters.Add(":Status", cmbStatus.Text);
                    cmd.Parameters.Add(":VenueID", txtVenueID.Text);
                    cmd.Parameters.Add(":OrganizerID", txtOrganizerID.Text);
                    cmd.Parameters.Add(":SponsorID", txtSponsorID.Text);
                    cmd.Parameters.Add(":EventID", txtEventID.Text);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Event Updated Successfully!");
                        ClearFields();

                        if (hasLoadedOnce)
                            LoadEvents();
                    }
                    else
                    {
                        MessageBox.Show("No Event Found with this ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        // ---------- DATAGRID CLICK ----------
        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEvents.Rows[e.RowIndex];

                txtEventID.Text = row.Cells["EVENTID"].Value.ToString();
                txtTitle.Text = row.Cells["TITLE"].Value.ToString();
                txtDescription.Text = row.Cells["DESCRIPTION"].Value.ToString();
                dtpStartDate.Value = Convert.ToDateTime(row.Cells["STARTDATE"].Value);
                dtpEndDate.Value = Convert.ToDateTime(row.Cells["ENDDATE"].Value);
                cmbStatus.Text = row.Cells["STATUS"].Value.ToString();
                txtVenueID.Text = row.Cells["VENUEID"].Value.ToString();
                txtOrganizerID.Text = row.Cells["ORGANIZERID"].Value.ToString();
                txtSponsorID.Text = row.Cells["SPONSORID"].Value.ToString();
            }
        }

        // ---------- CLEAR ----------
        private void ClearFields()
        {
            txtEventID.Clear();
            txtTitle.Clear();
            txtDescription.Clear();
            txtVenueID.Clear();
            txtOrganizerID.Clear();
            txtSponsorID.Clear();

            cmbStatus.SelectedIndex = -1;

            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}