namespace WindowsFormsApp4
{
    partial class Attendess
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAttendeeID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnAddAttendee = new System.Windows.Forms.Button();
            this.btnLoadAttendees = new System.Windows.Forms.Button();
            this.btnDeleteAttendee = new System.Windows.Forms.Button();
            this.btnUpdateAttendee = new System.Windows.Forms.Button();
            this.dgvAttendees = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendees)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Attendee ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Email";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 146);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Phone";
            // 
            // txtAttendeeID
            // 
            this.txtAttendeeID.Location = new System.Drawing.Point(123, 6);
            this.txtAttendeeID.Name = "txtAttendeeID";
            this.txtAttendeeID.Size = new System.Drawing.Size(198, 26);
            this.txtAttendeeID.TabIndex = 4;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(123, 53);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(198, 26);
            this.txtName.TabIndex = 5;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(123, 95);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(198, 26);
            this.txtEmail.TabIndex = 6;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(123, 140);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(198, 26);
            this.txtPhone.TabIndex = 7;
            // 
            // btnAddAttendee
            // 
            this.btnAddAttendee.Location = new System.Drawing.Point(12, 199);
            this.btnAddAttendee.Name = "btnAddAttendee";
            this.btnAddAttendee.Size = new System.Drawing.Size(138, 38);
            this.btnAddAttendee.TabIndex = 8;
            this.btnAddAttendee.Text = "Add Attendee";
            this.btnAddAttendee.UseVisualStyleBackColor = true;
            this.btnAddAttendee.Click += new System.EventHandler(this.btnAddAttendee_Click);
            // 
            // btnLoadAttendees
            // 
            this.btnLoadAttendees.Location = new System.Drawing.Point(197, 199);
            this.btnLoadAttendees.Name = "btnLoadAttendees";
            this.btnLoadAttendees.Size = new System.Drawing.Size(148, 38);
            this.btnLoadAttendees.TabIndex = 9;
            this.btnLoadAttendees.Text = "Load Attendees";
            this.btnLoadAttendees.UseVisualStyleBackColor = true;
            this.btnLoadAttendees.Click += new System.EventHandler(this.btnLoadAttendees_Click);
            // 
            // btnDeleteAttendee
            // 
            this.btnDeleteAttendee.Location = new System.Drawing.Point(384, 199);
            this.btnDeleteAttendee.Name = "btnDeleteAttendee";
            this.btnDeleteAttendee.Size = new System.Drawing.Size(138, 38);
            this.btnDeleteAttendee.TabIndex = 10;
            this.btnDeleteAttendee.Text = "Delete Attendee";
            this.btnDeleteAttendee.UseVisualStyleBackColor = true;
            this.btnDeleteAttendee.Click += new System.EventHandler(this.btnDeleteAttendee_Click);
            // 
            // btnUpdateAttendee
            // 
            this.btnUpdateAttendee.Location = new System.Drawing.Point(557, 199);
            this.btnUpdateAttendee.Name = "btnUpdateAttendee";
            this.btnUpdateAttendee.Size = new System.Drawing.Size(166, 38);
            this.btnUpdateAttendee.TabIndex = 11;
            this.btnUpdateAttendee.Text = "Update Attendee";
            this.btnUpdateAttendee.UseVisualStyleBackColor = true;
            this.btnUpdateAttendee.Click += new System.EventHandler(this.btnUpdateAttendee_Click);
            // 
            // dgvAttendees
            // 
            this.dgvAttendees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttendees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAttendees.Location = new System.Drawing.Point(12, 254);
            this.dgvAttendees.Name = "dgvAttendees";
            this.dgvAttendees.ReadOnly = true;
            this.dgvAttendees.RowHeadersWidth = 62;
            this.dgvAttendees.RowTemplate.Height = 28;
            this.dgvAttendees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendees.Size = new System.Drawing.Size(761, 184);
            this.dgvAttendees.TabIndex = 12;
            // 
            // Attendess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvAttendees);
            this.Controls.Add(this.btnUpdateAttendee);
            this.Controls.Add(this.btnDeleteAttendee);
            this.Controls.Add(this.btnLoadAttendees);
            this.Controls.Add(this.btnAddAttendee);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtAttendeeID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Attendess";
            this.Text = "Attendess";
            this.Load += new System.EventHandler(this.Attendess_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendees)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAttendeeID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnAddAttendee;
        private System.Windows.Forms.Button btnLoadAttendees;
        private System.Windows.Forms.Button btnDeleteAttendee;
        private System.Windows.Forms.Button btnUpdateAttendee;
        private System.Windows.Forms.DataGridView dgvAttendees;
    }
}