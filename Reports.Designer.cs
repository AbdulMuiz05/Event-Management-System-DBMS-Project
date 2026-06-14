namespace WindowsFormsApp4
{
    partial class Reports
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
            this.btnEventDetails = new System.Windows.Forms.Button();
            this.btnTicketSales = new System.Windows.Forms.Button();
            this.btnVIPAttendees = new System.Windows.Forms.Button();
            this.btnSessionSummary = new System.Windows.Forms.Button();
            this.btnFullReport = new System.Windows.Forms.Button();
            this.dgvReports = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEventDetails
            // 
            this.btnEventDetails.Location = new System.Drawing.Point(12, 12);
            this.btnEventDetails.Name = "btnEventDetails";
            this.btnEventDetails.Size = new System.Drawing.Size(153, 50);
            this.btnEventDetails.TabIndex = 0;
            this.btnEventDetails.Text = "Event Details";
            this.btnEventDetails.UseVisualStyleBackColor = true;
            this.btnEventDetails.Click += new System.EventHandler(this.btnEventDetails_Click);
            // 
            // btnTicketSales
            // 
            this.btnTicketSales.Location = new System.Drawing.Point(218, 12);
            this.btnTicketSales.Name = "btnTicketSales";
            this.btnTicketSales.Size = new System.Drawing.Size(156, 50);
            this.btnTicketSales.TabIndex = 1;
            this.btnTicketSales.Text = "Ticket Sales";
            this.btnTicketSales.UseVisualStyleBackColor = true;
            this.btnTicketSales.Click += new System.EventHandler(this.btnTicketSales_Click);
            // 
            // btnVIPAttendees
            // 
            this.btnVIPAttendees.Location = new System.Drawing.Point(440, 12);
            this.btnVIPAttendees.Name = "btnVIPAttendees";
            this.btnVIPAttendees.Size = new System.Drawing.Size(156, 50);
            this.btnVIPAttendees.TabIndex = 2;
            this.btnVIPAttendees.Text = "VIP Attendees";
            this.btnVIPAttendees.UseVisualStyleBackColor = true;
            this.btnVIPAttendees.Click += new System.EventHandler(this.btnVIPAttendees_Click);
            // 
            // btnSessionSummary
            // 
            this.btnSessionSummary.Location = new System.Drawing.Point(634, 12);
            this.btnSessionSummary.Name = "btnSessionSummary";
            this.btnSessionSummary.Size = new System.Drawing.Size(154, 50);
            this.btnSessionSummary.TabIndex = 3;
            this.btnSessionSummary.Text = "Session Summary";
            this.btnSessionSummary.UseVisualStyleBackColor = true;
            this.btnSessionSummary.Click += new System.EventHandler(this.btnSessionSummary_Click);
            // 
            // btnFullReport
            // 
            this.btnFullReport.Location = new System.Drawing.Point(209, 96);
            this.btnFullReport.Name = "btnFullReport";
            this.btnFullReport.Size = new System.Drawing.Size(337, 57);
            this.btnFullReport.TabIndex = 4;
            this.btnFullReport.Text = "Full Database Report";
            this.btnFullReport.UseVisualStyleBackColor = true;
            this.btnFullReport.Click += new System.EventHandler(this.btnFullReport_Click);
            // 
            // dgvReports
            // 
            this.dgvReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReports.Location = new System.Drawing.Point(12, 187);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.RowHeadersWidth = 62;
            this.dgvReports.RowTemplate.Height = 28;
            this.dgvReports.Size = new System.Drawing.Size(1500, 700);
            this.dgvReports.TabIndex = 5;
            // 
            // Reports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvReports);
            this.Controls.Add(this.btnFullReport);
            this.Controls.Add(this.btnSessionSummary);
            this.Controls.Add(this.btnVIPAttendees);
            this.Controls.Add(this.btnTicketSales);
            this.Controls.Add(this.btnEventDetails);
            this.Name = "Reports";
            this.Text = "Reports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEventDetails;
        private System.Windows.Forms.Button btnTicketSales;
        private System.Windows.Forms.Button btnVIPAttendees;
        private System.Windows.Forms.Button btnSessionSummary;
        private System.Windows.Forms.Button btnFullReport;
        private System.Windows.Forms.DataGridView dgvReports;
    }
}