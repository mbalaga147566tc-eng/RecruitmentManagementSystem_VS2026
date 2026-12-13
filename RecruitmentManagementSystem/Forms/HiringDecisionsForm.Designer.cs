namespace RecruitmentManagementSystem.Forms
{
    partial class HiringDecisionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.Label lblOutcome;
        private System.Windows.Forms.ComboBox cmbOutcome;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.NumericUpDown numOfferedSalary;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblDecisionNotes;
        private System.Windows.Forms.TextBox txtDecisionNotes;
        private System.Windows.Forms.Button btnCommit;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView gridDecisions;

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
            this.btnCommit = new System.Windows.Forms.Button();
            this.txtDecisionNotes = new System.Windows.Forms.TextBox();
            this.lblDecisionNotes = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.numOfferedSalary = new System.Windows.Forms.NumericUpDown();
            this.lblSalary = new System.Windows.Forms.Label();
            this.cmbOutcome = new System.Windows.Forms.ComboBox();
            this.lblOutcome = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.lblApp = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridDecisions = new System.Windows.Forms.DataGridView();
            this.topCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOfferedSalary)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDecisions)).BeginInit();
            this.SuspendLayout();
            // 
            // topCard
            // 
            this.topCard.BackColor = System.Drawing.Color.White;
            this.topCard.Controls.Add(this.btnCommit);
            this.topCard.Controls.Add(this.txtDecisionNotes);
            this.topCard.Controls.Add(this.lblDecisionNotes);
            this.topCard.Controls.Add(this.dtpStartDate);
            this.topCard.Controls.Add(this.lblStartDate);
            this.topCard.Controls.Add(this.numOfferedSalary);
            this.topCard.Controls.Add(this.lblSalary);
            this.topCard.Controls.Add(this.cmbOutcome);
            this.topCard.Controls.Add(this.lblOutcome);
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
            this.lblTitle.Size = new System.Drawing.Size(262, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Final Offer & Hiring Decision Execution";
            // 
            // lblApp
            // 
            this.lblApp.AutoSize = true;
            this.lblApp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApp.Location = new System.Drawing.Point(16, 36);
            this.lblApp.Name = "lblApp";
            this.lblApp.Size = new System.Drawing.Size(123, 15);
            this.lblApp.TabIndex = 1;
            this.lblApp.Text = "Candidate Application";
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
            // lblOutcome
            // 
            this.lblOutcome.AutoSize = true;
            this.lblOutcome.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutcome.Location = new System.Drawing.Point(456, 36);
            this.lblOutcome.Name = "lblOutcome";
            this.lblOutcome.Size = new System.Drawing.Size(83, 15);
            this.lblOutcome.TabIndex = 3;
            this.lblOutcome.Text = "Final Outcome";
            // 
            // cmbOutcome
            // 
            this.cmbOutcome.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOutcome.FormattingEnabled = true;
            this.cmbOutcome.Items.AddRange(new object[] {
            "Offer",
            "Hired",
            "Rejected",
            "Withdrawn"});
            this.cmbOutcome.Location = new System.Drawing.Point(456, 56);
            this.cmbOutcome.Name = "cmbOutcome";
            this.cmbOutcome.Size = new System.Drawing.Size(155, 24);
            this.cmbOutcome.TabIndex = 4;
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalary.Location = new System.Drawing.Point(623, 36);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(129, 15);
            this.lblSalary.TabIndex = 5;
            this.lblSalary.Text = "Offered Monthly Salary";
            // 
            // numOfferedSalary
            // 
            this.numOfferedSalary.DecimalPlaces = 2;
            this.numOfferedSalary.Location = new System.Drawing.Point(623, 56);
            this.numOfferedSalary.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numOfferedSalary.Name = "numOfferedSalary";
            this.numOfferedSalary.Size = new System.Drawing.Size(145, 24);
            this.numOfferedSalary.TabIndex = 6;
            this.numOfferedSalary.Value = new decimal(new int[] {
            75000,
            0,
            0,
            0});
            // 
            // lblStartDate
            // 
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStartDate.Location = new System.Drawing.Point(780, 36);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Size = new System.Drawing.Size(109, 15);
            this.lblStartDate.TabIndex = 7;
            this.lblStartDate.Text = "Proposed Start Date";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(780, 56);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(165, 24);
            this.dtpStartDate.TabIndex = 8;
            // 
            // lblDecisionNotes
            // 
            this.lblDecisionNotes.AutoSize = true;
            this.lblDecisionNotes.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDecisionNotes.Location = new System.Drawing.Point(16, 88);
            this.lblDecisionNotes.Name = "lblDecisionNotes";
            this.lblDecisionNotes.Size = new System.Drawing.Size(173, 15);
            this.lblDecisionNotes.TabIndex = 9;
            this.lblDecisionNotes.Text = "Compensation & Approval Notes";
            // 
            // txtDecisionNotes
            // 
            this.txtDecisionNotes.Location = new System.Drawing.Point(16, 108);
            this.txtDecisionNotes.Name = "txtDecisionNotes";
            this.txtDecisionNotes.Size = new System.Drawing.Size(752, 24);
            this.txtDecisionNotes.TabIndex = 10;
            // 
            // btnCommit
            // 
            this.btnCommit.Location = new System.Drawing.Point(780, 104);
            this.btnCommit.Name = "btnCommit";
            this.btnCommit.Size = new System.Drawing.Size(165, 34);
            this.btnCommit.TabIndex = 11;
            this.btnCommit.Text = "Commit Final Decision";
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.gridDecisions);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(14);
            this.gridCard.Size = new System.Drawing.Size(1056, 554);
            this.gridCard.TabIndex = 1;
            // 
            // gridDecisions
            // 
            this.gridDecisions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridDecisions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDecisions.Location = new System.Drawing.Point(14, 14);
            this.gridDecisions.Name = "gridDecisions";
            this.gridDecisions.Size = new System.Drawing.Size(1028, 526);
            this.gridDecisions.TabIndex = 0;
            // 
            // HiringDecisionsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.topCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HiringDecisionsForm";
            this.Text = "Hiring & Offer Decisions";
            this.topCard.ResumeLayout(false);
            this.topCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numOfferedSalary)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDecisions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
