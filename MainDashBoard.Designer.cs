namespace WindowsFormsApp4
{
    partial class MainDashBoard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnManageEvents = new System.Windows.Forms.Button();
            this.btnManageAttendees = new System.Windows.Forms.Button();
            this.btnBookTickets = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnManageSessions = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageEvents
            // 
            this.btnManageEvents.Location = new System.Drawing.Point(33, 165);
            this.btnManageEvents.Name = "btnManageEvents";
            this.btnManageEvents.Size = new System.Drawing.Size(142, 58);
            this.btnManageEvents.TabIndex = 0;
            this.btnManageEvents.Text = "Manage Events";
            this.btnManageEvents.UseVisualStyleBackColor = true;
            this.btnManageEvents.Click += new System.EventHandler(this.btnManageEvents_Click_1);
            // 
            // btnManageAttendees
            // 
            this.btnManageAttendees.Location = new System.Drawing.Point(218, 165);
            this.btnManageAttendees.Name = "btnManageAttendees";
            this.btnManageAttendees.Size = new System.Drawing.Size(159, 58);
            this.btnManageAttendees.TabIndex = 2;
            this.btnManageAttendees.Text = "Manage Attendees";
            this.btnManageAttendees.UseVisualStyleBackColor = true;
            this.btnManageAttendees.Click += new System.EventHandler(this.btnManageAttendees_Click);
            // 
            // btnBookTickets
            // 
            this.btnBookTickets.Location = new System.Drawing.Point(416, 165);
            this.btnBookTickets.Name = "btnBookTickets";
            this.btnBookTickets.Size = new System.Drawing.Size(141, 58);
            this.btnBookTickets.TabIndex = 3;
            this.btnBookTickets.Text = "Book Tickets";
            this.btnBookTickets.UseVisualStyleBackColor = true;
            this.btnBookTickets.Click += new System.EventHandler(this.btnBookTickets_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(603, 165);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(131, 58);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(296, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "Event Management system";
            // 
            // btnManageSessions
            // 
            this.btnManageSessions.Location = new System.Drawing.Point(33, 263);
            this.btnManageSessions.Name = "btnManageSessions";
            this.btnManageSessions.Size = new System.Drawing.Size(142, 52);
            this.btnManageSessions.TabIndex = 6;
            this.btnManageSessions.Text = "Manage Sessions";
            this.btnManageSessions.UseVisualStyleBackColor = true;
            this.btnManageSessions.Click += new System.EventHandler(this.btnManageSessions_Click);
            // 
            // MainDashBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnManageSessions);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnBookTickets);
            this.Controls.Add(this.btnManageAttendees);
            this.Controls.Add(this.btnManageEvents);
            this.Name = "MainDashBoard";
            this.Text = "MainDashBoard";
            this.Load += new System.EventHandler(this.MainDashBoard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnManageEvents;
        private System.Windows.Forms.Button btnManageAttendees;
        private System.Windows.Forms.Button btnBookTickets;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnManageSessions;
    }
}