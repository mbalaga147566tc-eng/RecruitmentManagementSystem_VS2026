namespace RecruitmentManagementSystem.Forms
{
    partial class InterviewsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.Label lblRound;
        private System.Windows.Forms.NumericUpDown numRound;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpSchedule;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblInterviewer;
        private System.Windows.Forms.TextBox txtInterviewer;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView gridInterviews;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.topCard = new System.Windows.Forms.Panel();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.txtInterviewer = new System.Windows.Forms.TextBox();
            this.lblInterviewer = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.dtpSchedule = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.numRound = new System.Windows.Forms.NumericUpDown();
            this.lblRound = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.lblApp = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridInterviews = new System.Windows.Forms.DataGridView();
            this.topCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRound)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridInterviews)).BeginInit();
            this.SuspendLayout();
            // 
            // topCard
            // 
            this.topCard.BackColor = System.Drawing.Color.White;
            this.topCard.Controls.Add(this.btnSchedule);
            this.topCard.Controls.Add(this.txtInterviewer);
            this.topCard.Controls.Add(this.lblInterviewer);
            this.topCard.Controls.Add(this.txtLocation);
            this.topCard.Controls.Add(this.lblLocation);
            this.topCard.Controls.Add(this.dtpSchedule);
            this.topCard.Controls.Add(this.lblDate);
            this.topCard.Controls.Add(this.cmbType);
            this.topCard.Controls.Add(this.lblType);
            this.topCard.Controls.Add(this.numRound);
            this.topCard.Controls.Add(this.lblRound);
            this.topCard.Controls.Add(this.cmbApplication);
            this.topCard.Controls.Add(this.lblApp);
            this.topCard.Controls.Add(this.lblTitle);
            this.topCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.topCard.Location = new System.Drawing.Point(0, 0);
            this.topCard.Name = "topCard";
            this.topCard.Padding = new System.Windows.Forms.Padding(16);
            this.topCard.Size = new System.Drawing.Size(1056, 168);
            this.topCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(257, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Schedule Candidate Interview Round";
            // 
            // lblApp
            // 
            this.lblApp.AutoSize = true;
            this.lblApp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApp.Location = new System.Drawing.Point(16, 36);
            this.lblApp.Name = "lblApp";
            this.lblApp.Size = new System.Drawing.Size(158, 15);
            this.lblApp.TabIndex = 1;
            this.lblApp.Text = "Active Candidate Application";
            // 
            // cmbApplication
            // 
            this.cmbApplication.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApplication.FormattingEnabled = true;
            this.cmbApplication.Location = new System.Drawing.Point(16, 56);
            this.cmbApplication.Name = "cmbApplication";
            this.cmbApplication.Size = new System.Drawing.Size(430, 24);
            this.cmbApplication.TabIndex = 2;
            // 
            // lblRound
            // 
            this.lblRound.AutoSize = true;
            this.lblRound.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRound.Location = new System.Drawing.Point(456, 36);
            this.lblRound.Name = "lblRound";
            this.lblRound.Size = new System.Drawing.Size(42, 15);
            this.lblRound.TabIndex = 3;
            this.lblRound.Text = "Round";
            // 
            // numRound
            // 
            this.numRound.Location = new System.Drawing.Point(456, 56);
            this.numRound.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numRound.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRound.Name = "numRound";
            this.numRound.Size = new System.Drawing.Size(70, 24);
            this.numRound.TabIndex = 4;
            this.numRound.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(538, 36);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(96, 15);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "Interview Format";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            "HR Initial",
            "Technical Panel",
            "Case Study",
            "Department Head",
            "Executive Final"});
            this.cmbType.Location = new System.Drawing.Point(538, 56);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(175, 24);
            this.cmbType.TabIndex = 6;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(725, 36);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(71, 15);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Date & Time";
            // 
            // dtpSchedule
            // 
            this.dtpSchedule.CustomFormat = "yyyy-MM-dd HH:mm";
            this.dtpSchedule.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSchedule.Location = new System.Drawing.Point(725, 56);
            this.dtpSchedule.Name = "dtpSchedule";
            this.dtpSchedule.Size = new System.Drawing.Size(220, 24);
            this.dtpSchedule.TabIndex = 8;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocation.Location = new System.Drawing.Point(16, 88);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(162, 15);
            this.lblLocation.TabIndex = 9;
            this.lblLocation.Text = "Meeting Room or Video Link";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(16, 108);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(360, 24);
            this.txtLocation.TabIndex = 10;
            this.txtLocation.Text = "Conference Room A / Microsoft Teams";
            // 
            // lblInterviewer
            // 
            this.lblInterviewer.AutoSize = true;
            this.lblInterviewer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInterviewer.Location = new System.Drawing.Point(386, 88);
            this.lblInterviewer.Name = "lblInterviewer";
            this.lblInterviewer.Size = new System.Drawing.Size(111, 15);
            this.lblInterviewer.TabIndex = 11;
            this.lblInterviewer.Text = "Lead Interviewer(s)";
            // 
            // txtInterviewer
            // 
            this.txtInterviewer.Location = new System.Drawing.Point(386, 108);
            this.txtInterviewer.Name = "txtInterviewer";
            this.txtInterviewer.Size = new System.Drawing.Size(327, 24);
            this.txtInterviewer.TabIndex = 12;
            this.txtInterviewer.Text = "David Chen";
            // 
            // btnSchedule
            // 
            this.btnSchedule.Location = new System.Drawing.Point(725, 104);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(220, 34);
            this.btnSchedule.TabIndex = 13;
            this.btnSchedule.Text = "Schedule Interview";
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.gridInterviews);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(14);
            this.gridCard.Size = new System.Drawing.Size(1056, 554);
            this.gridCard.TabIndex = 1;
            // 
            // gridInterviews
            // 
            this.gridInterviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridInterviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridInterviews.Location = new System.Drawing.Point(14, 14);
            this.gridInterviews.Name = "gridInterviews";
            this.gridInterviews.Size = new System.Drawing.Size(1028, 526);
            this.gridInterviews.TabIndex = 0;
            // 
            // InterviewsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.topCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "InterviewsForm";
            this.Text = "Interview Scheduling";
            this.topCard.ResumeLayout(false);
            this.topCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRound)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridInterviews)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
