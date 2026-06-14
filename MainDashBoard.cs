using System;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class MainDashBoard : Form
    {
        public MainDashBoard()
        {
            InitializeComponent();
        }
        private void btnManageEvents_Click_1(object sender, EventArgs e)
        {
            Events ev = new Events();
            ev.Show();
        }
        private void btnManageEvents_Click(object sender, EventArgs e)
        {
            Events ev = new Events();
            ev.Show();
        }

        private void btnManageAttendees_Click(object sender, EventArgs e)
        {
            Attendess attendeesForm = new Attendess();
            attendeesForm.Show();
        }

        private void btnBookTickets_Click(object sender, EventArgs e)
        {
            Tickets ticketsForm = new Tickets();
            ticketsForm.Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Reports reportsForm = new Reports();
            reportsForm.Show();
        }

        private void btnManageSessions_Click(object sender, EventArgs e)
        {
            Sessions sessionsForm = new Sessions();
            sessionsForm.Show();
        }

        private void MainDashBoard_Load(object sender, EventArgs e)
        {

        }
    }
}