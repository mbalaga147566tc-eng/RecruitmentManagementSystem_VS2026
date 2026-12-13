namespace RecruitmentManagementSystem.Forms
{
    partial class ApplicationsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topCard;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblAppCode;
        private System.Windows.Forms.TextBox txtAppCode;
        private System.Windows.Forms.Label lblVacancy;
        private System.Windows.Forms.ComboBox cmbVacancy;
        private System.Windows.Forms.Label lblApplicant;
        private System.Windows.Forms.ComboBox cmbApplicant;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.ComboBox cmbSource;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.NumericUpDown numExpectedSalary;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.Panel filterBar;
        private System.Windows.Forms.Label lblStageFilter;
        private System.Windows.Forms.ComboBox cmbStageFilter;
        private System.Windows.Forms.DataGridView gridApplications;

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
            this.lblNew = new System.Windows.Forms.Label();
            this.lblAppCode = new System.Windows.Forms.Label();
            this.txtAppCode = new System.Windows.Forms.TextBox();
            this.lblVacancy = new System.Windows.Forms.Label();
            this.cmbVacancy = new System.Windows.Forms.ComboBox();
            this.lblApplicant = new System.Windows.Forms.Label();
            this.cmbApplicant = new System.Windows.Forms.ComboBox();
            this.lblSource = new System.Windows.Forms.Label();
            this.cmbSource = new System.Windows.Forms.ComboBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.numExpectedSalary = new System.Windows.Forms.NumericUpDown();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridApplications = new System.Windows.Forms.DataGridView();
            this.filterBar = new System.Windows.Forms.Panel();
            this.lblStageFilter = new System.Windows.Forms.Label();
            this.cmbStageFilter = new System.Windows.Forms.ComboBox();
            this.topCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExpectedSalary)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridApplications)).BeginInit();
            this.filterBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // topCard
            // 
            this.topCard.BackColor = System.Drawing.Color.White;
            this.topCard.Controls.Add(this.btnSubmit);
            this.topCard.Controls.Add(this.numExpectedSalary);
            this.topCard.Controls.Add(this.lblSalary);
            this.topCard.Controls.Add(this.cmbSource);
            this.topCard.Controls.Add(this.lblSource);
            this.topCard.Controls.Add(this.cmbApplicant);
            this.topCard.Controls.Add(this.lblApplicant);
            this.topCard.Controls.Add(this.cmbVacancy);
            this.topCard.Controls.Add(this.lblVacancy);
            this.topCard.Controls.Add(this.txtAppCode);
            this.topCard.Controls.Add(this.lblAppCode);
            this.topCard.Controls.Add(this.lblNew);
            this.topCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.topCard.Location = new System.Drawing.Point(0, 0);
            this.topCard.Name = "topCard";
            this.topCard.Padding = new System.Windows.Forms.Padding(16);
            this.topCard.Size = new System.Drawing.Size(1056, 144);
            this.topCard.TabIndex = 0;
            // 
            // lblNew
            // 
            this.lblNew.AutoSize = true;
            this.lblNew.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNew.Location = new System.Drawing.Point(16, 12);
            this.lblNew.Name = "lblNew";
            this.lblNew.Size = new System.Drawing.Size(181, 20);
            this.lblNew.TabIndex = 0;
            this.lblNew.Text = "Log New Job Application";
            // 
            // lblAppCode
            // 
            this.lblAppCode.AutoSize = true;
            this.lblAppCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppCode.Location = new System.Drawing.Point(16, 38);
            this.lblAppCode.Name = "lblAppCode";
            this.lblAppCode.Size = new System.Drawing.Size(98, 15);
            this.lblAppCode.TabIndex = 1;
            this.lblAppCode.Text = "Application Code";
            // 
            // txtAppCode
            // 
            this.txtAppCode.Location = new System.Drawing.Point(16, 58);
            this.txtAppCode.Name = "txtAppCode";
            this.txtAppCode.Size = new System.Drawing.Size(140, 24);
            this.txtAppCode.TabIndex = 2;
            // 
            // lblVacancy
            // 
            this.lblVacancy.AutoSize = true;
            this.lblVacancy.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVacancy.Location = new System.Drawing.Point(166, 38);
            this.lblVacancy.Name = "lblVacancy";
            this.lblVacancy.Size = new System.Drawing.Size(102, 15);
            this.lblVacancy.TabIndex = 3;
            this.lblVacancy.Text = "Open Job Vacancy";
            // 
            // cmbVacancy
            // 
            this.cmbVacancy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVacancy.FormattingEnabled = true;
            this.cmbVacancy.Location = new System.Drawing.Point(166, 58);
            this.cmbVacancy.Name = "cmbVacancy";
            this.cmbVacancy.Size = new System.Drawing.Size(285, 24);
            this.cmbVacancy.TabIndex = 4;
            // 
            // lblApplicant
            // 
            this.lblApplicant.AutoSize = true;
            this.lblApplicant.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicant.Location = new System.Drawing.Point(461, 38);
            this.lblApplicant.Name = "lblApplicant";
            this.lblApplicant.Size = new System.Drawing.Size(57, 15);
            this.lblApplicant.TabIndex = 5;
            this.lblApplicant.Text = "Applicant";
            // 
            // cmbApplicant
            // 
            this.cmbApplicant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApplicant.FormattingEnabled = true;
            this.cmbApplicant.Location = new System.Drawing.Point(461, 58);
            this.cmbApplicant.Name = "cmbApplicant";
            this.cmbApplicant.Size = new System.Drawing.Size(285, 24);
            this.cmbApplicant.TabIndex = 6;
            // 
            // lblSource
            // 
            this.lblSource.AutoSize = true;
            this.lblSource.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSource.Location = new System.Drawing.Point(756, 38);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(89, 15);
            this.lblSource.TabIndex = 7;
            this.lblSource.Text = "Source Channel";
            // 
            // cmbSource
            // 
            this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSource.FormattingEnabled = true;
            this.cmbSource.Items.AddRange(new object[] {
            "Careers Portal",
            "LinkedIn",
            "JobStreet",
            "Employee Referral",
            "Direct Walk-In"});
            this.cmbSource.Location = new System.Drawing.Point(756, 58);
            this.cmbSource.Name = "cmbSource";
            this.cmbSource.Size = new System.Drawing.Size(145, 24);
            this.cmbSource.TabIndex = 8;
            // 
            // lblSalary
            // 
            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalary.Location = new System.Drawing.Point(911, 38);
            this.lblSalary.Name = "lblSalary";
            this.lblSalary.Size = new System.Drawing.Size(88, 15);
            this.lblSalary.TabIndex = 9;
            this.lblSalary.Text = "Expected Salary";
            // 
            // numExpectedSalary
            // 
            this.numExpectedSalary.DecimalPlaces = 2;
            this.numExpectedSalary.Location = new System.Drawing.Point(911, 58);
            this.numExpectedSalary.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numExpectedSalary.Name = "numExpectedSalary";
            this.numExpectedSalary.Size = new System.Drawing.Size(124, 24);
            this.numExpectedSalary.TabIndex = 10;
            this.numExpectedSalary.Value = new decimal(new int[] {
            55000,
            0,
            0,
            0});
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(16, 94);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(180, 34);
            this.btnSubmit.TabIndex = 11;
            this.btnSubmit.Text = "Submit Application";
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.gridApplications);
            this.gridCard.Controls.Add(this.filterBar);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 144);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(14);
            this.gridCard.Size = new System.Drawing.Size(1056, 578);
            this.gridCard.TabIndex = 1;
            // 
            // gridApplications
            // 
            this.gridApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridApplications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridApplications.Location = new System.Drawing.Point(14, 54);
            this.gridApplications.Name = "gridApplications";
            this.gridApplications.Size = new System.Drawing.Size(1028, 510);
            this.gridApplications.TabIndex = 1;
            // 
            // filterBar
            // 
            this.filterBar.Controls.Add(this.lblStageFilter);
            this.filterBar.Controls.Add(this.cmbStageFilter);
            this.filterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.filterBar.Location = new System.Drawing.Point(14, 14);
            this.filterBar.Name = "filterBar";
            this.filterBar.Size = new System.Drawing.Size(1028, 40);
            this.filterBar.TabIndex = 0;
            // 
            // lblStageFilter
            // 
            this.lblStageFilter.AutoSize = true;
            this.lblStageFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStageFilter.Location = new System.Drawing.Point(0, 8);
            this.lblStageFilter.Name = "lblStageFilter";
            this.lblStageFilter.Size = new System.Drawing.Size(96, 17);
            this.lblStageFilter.TabIndex = 0;
            this.lblStageFilter.Text = "Filter by Stage:";
            // 
            // cmbStageFilter
            // 
            this.cmbStageFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStageFilter.FormattingEnabled = true;
            this.cmbStageFilter.Items.AddRange(new object[] {
            "All",
            "Applied",
            "Screening",
            "Interview",
            "Evaluation",
            "Offer",
            "Hired",
            "Rejected"});
            this.cmbStageFilter.Location = new System.Drawing.Point(108, 4);
            this.cmbStageFilter.Name = "cmbStageFilter";
            this.cmbStageFilter.Size = new System.Drawing.Size(190, 24);
            this.cmbStageFilter.TabIndex = 1;
            // 
            // ApplicationsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.topCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ApplicationsForm";
            this.Text = "Job Applications";
            this.topCard.ResumeLayout(false);
            this.topCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExpectedSalary)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridApplications)).EndInit();
            this.filterBar.ResumeLayout(false);
            this.filterBar.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
