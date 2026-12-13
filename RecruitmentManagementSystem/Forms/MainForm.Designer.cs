namespace RecruitmentManagementSystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel brandBox;
        private System.Windows.Forms.PictureBox picBrandBadge;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.Label lblVer;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavVacancies;
        private System.Windows.Forms.Button btnNavApplicants;
        private System.Windows.Forms.Button btnNavApplications;
        private System.Windows.Forms.Button btnNavScreening;
        private System.Windows.Forms.Button btnNavInterviews;
        private System.Windows.Forms.Button btnNavEvaluations;
        private System.Windows.Forms.Button btnNavHiring;
        private System.Windows.Forms.Button btnNavHistory;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblModuleTitle;
        private System.Windows.Forms.Label lblRecruiterBadge;
        private System.Windows.Forms.Panel contentHostPanel;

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
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.brandBox = new System.Windows.Forms.Panel();
            this.picBrandBadge = new System.Windows.Forms.PictureBox();
            this.lblApp = new System.Windows.Forms.Label();
            this.lblVer = new System.Windows.Forms.Label();
            this.btnNavDashboard = new System.Windows.Forms.Button();
            this.btnNavVacancies = new System.Windows.Forms.Button();
            this.btnNavApplicants = new System.Windows.Forms.Button();
            this.btnNavApplications = new System.Windows.Forms.Button();
            this.btnNavScreening = new System.Windows.Forms.Button();
            this.btnNavInterviews = new System.Windows.Forms.Button();
            this.btnNavEvaluations = new System.Windows.Forms.Button();
            this.btnNavHiring = new System.Windows.Forms.Button();
            this.btnNavHistory = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblModuleTitle = new System.Windows.Forms.Label();
            this.lblRecruiterBadge = new System.Windows.Forms.Label();
            this.contentHostPanel = new System.Windows.Forms.Panel();
            this.sidebarPanel.SuspendLayout();
            this.brandBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandBadge)).BeginInit();
            this.headerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(251)))), ((int)(((byte)(253)))));
            this.sidebarPanel.Controls.Add(this.btnNavReports);
            this.sidebarPanel.Controls.Add(this.btnNavHistory);
            this.sidebarPanel.Controls.Add(this.btnNavHiring);
            this.sidebarPanel.Controls.Add(this.btnNavEvaluations);
            this.sidebarPanel.Controls.Add(this.btnNavInterviews);
            this.sidebarPanel.Controls.Add(this.btnNavScreening);
            this.sidebarPanel.Controls.Add(this.btnNavApplications);
            this.sidebarPanel.Controls.Add(this.btnNavApplicants);
            this.sidebarPanel.Controls.Add(this.btnNavVacancies);
            this.sidebarPanel.Controls.Add(this.btnNavDashboard);
            this.sidebarPanel.Controls.Add(this.brandBox);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(248, 820);
            this.sidebarPanel.TabIndex = 0;
            // 
            // brandBox
            // 
            this.brandBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(251)))), ((int)(((byte)(253)))));
            this.brandBox.Controls.Add(this.picBrandBadge);
            this.brandBox.Controls.Add(this.lblApp);
            this.brandBox.Controls.Add(this.lblVer);
            this.brandBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.brandBox.Location = new System.Drawing.Point(0, 0);
            this.brandBox.Name = "brandBox";
            this.brandBox.Size = new System.Drawing.Size(248, 72);
            this.brandBox.TabIndex = 0;
            // 
            // picBrandBadge
            // 
            this.picBrandBadge.Location = new System.Drawing.Point(16, 20);
            this.picBrandBadge.Name = "picBrandBadge";
            this.picBrandBadge.Size = new System.Drawing.Size(30, 30);
            this.picBrandBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picBrandBadge.TabIndex = 0;
            this.picBrandBadge.TabStop = false;
            // 
            // lblApp
            // 
            this.lblApp.AutoSize = true;
            this.lblApp.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblApp.Location = new System.Drawing.Point(54, 15);
            this.lblApp.Name = "lblApp";
            this.lblApp.Size = new System.Drawing.Size(113, 21);
            this.lblApp.TabIndex = 1;
            this.lblApp.Text = "TALENT SUITE";
            // 
            // lblVer
            // 
            this.lblVer.AutoSize = true;
            this.lblVer.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblVer.Location = new System.Drawing.Point(54, 38);
            this.lblVer.Name = "lblVer";
            this.lblVer.Size = new System.Drawing.Size(147, 13);
            this.lblVer.TabIndex = 2;
            this.lblVer.Text = "MySQL 8 + Crystal Reports";
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.FlatAppearance.BorderSize = 0;
            this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 86);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavDashboard.Size = new System.Drawing.Size(222, 38);
            this.btnNavDashboard.TabIndex = 1;
            this.btnNavDashboard.Tag = "dashboard";
            this.btnNavDashboard.Text = "   Dashboard";
            this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavVacancies
            // 
            this.btnNavVacancies.FlatAppearance.BorderSize = 0;
            this.btnNavVacancies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavVacancies.Location = new System.Drawing.Point(12, 128);
            this.btnNavVacancies.Name = "btnNavVacancies";
            this.btnNavVacancies.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavVacancies.Size = new System.Drawing.Size(222, 38);
            this.btnNavVacancies.TabIndex = 2;
            this.btnNavVacancies.Tag = "vacancies";
            this.btnNavVacancies.Text = "   Job Vacancies & Reqs";
            this.btnNavVacancies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVacancies.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavApplicants
            // 
            this.btnNavApplicants.FlatAppearance.BorderSize = 0;
            this.btnNavApplicants.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavApplicants.Location = new System.Drawing.Point(12, 170);
            this.btnNavApplicants.Name = "btnNavApplicants";
            this.btnNavApplicants.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavApplicants.Size = new System.Drawing.Size(222, 38);
            this.btnNavApplicants.TabIndex = 3;
            this.btnNavApplicants.Tag = "applicants";
            this.btnNavApplicants.Text = "   Applicants Directory";
            this.btnNavApplicants.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavApplicants.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavApplications
            // 
            this.btnNavApplications.FlatAppearance.BorderSize = 0;
            this.btnNavApplications.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavApplications.Location = new System.Drawing.Point(12, 212);
            this.btnNavApplications.Name = "btnNavApplications";
            this.btnNavApplications.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavApplications.Size = new System.Drawing.Size(222, 38);
            this.btnNavApplications.TabIndex = 4;
            this.btnNavApplications.Tag = "applications";
            this.btnNavApplications.Text = "   Job Applications";
            this.btnNavApplications.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavApplications.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavScreening
            // 
            this.btnNavScreening.FlatAppearance.BorderSize = 0;
            this.btnNavScreening.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavScreening.Location = new System.Drawing.Point(12, 254);
            this.btnNavScreening.Name = "btnNavScreening";
            this.btnNavScreening.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavScreening.Size = new System.Drawing.Size(222, 38);
            this.btnNavScreening.TabIndex = 5;
            this.btnNavScreening.Tag = "screening";
            this.btnNavScreening.Text = "   Initial Screening";
            this.btnNavScreening.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavScreening.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavInterviews
            // 
            this.btnNavInterviews.FlatAppearance.BorderSize = 0;
            this.btnNavInterviews.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavInterviews.Location = new System.Drawing.Point(12, 296);
            this.btnNavInterviews.Name = "btnNavInterviews";
            this.btnNavInterviews.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavInterviews.Size = new System.Drawing.Size(222, 38);
            this.btnNavInterviews.TabIndex = 6;
            this.btnNavInterviews.Tag = "interviews";
            this.btnNavInterviews.Text = "   Interview Scheduling";
            this.btnNavInterviews.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavInterviews.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavEvaluations
            // 
            this.btnNavEvaluations.FlatAppearance.BorderSize = 0;
            this.btnNavEvaluations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavEvaluations.Location = new System.Drawing.Point(12, 338);
            this.btnNavEvaluations.Name = "btnNavEvaluations";
            this.btnNavEvaluations.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavEvaluations.Size = new System.Drawing.Size(222, 38);
            this.btnNavEvaluations.TabIndex = 7;
            this.btnNavEvaluations.Tag = "evaluations";
            this.btnNavEvaluations.Text = "   Applicant Evaluations";
            this.btnNavEvaluations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavEvaluations.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavHiring
            // 
            this.btnNavHiring.FlatAppearance.BorderSize = 0;
            this.btnNavHiring.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHiring.Location = new System.Drawing.Point(12, 380);
            this.btnNavHiring.Name = "btnNavHiring";
            this.btnNavHiring.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavHiring.Size = new System.Drawing.Size(222, 38);
            this.btnNavHiring.TabIndex = 8;
            this.btnNavHiring.Tag = "hiring";
            this.btnNavHiring.Text = "   Hiring & Offer Decisions";
            this.btnNavHiring.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHiring.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavHistory
            // 
            this.btnNavHistory.FlatAppearance.BorderSize = 0;
            this.btnNavHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHistory.Location = new System.Drawing.Point(12, 422);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavHistory.Size = new System.Drawing.Size(222, 38);
            this.btnNavHistory.TabIndex = 9;
            this.btnNavHistory.Tag = "history";
            this.btnNavHistory.Text = "   Recruitment History";
            this.btnNavHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHistory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // btnNavReports
            // 
            this.btnNavReports.FlatAppearance.BorderSize = 0;
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Location = new System.Drawing.Point(12, 464);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnNavReports.Size = new System.Drawing.Size(222, 38);
            this.btnNavReports.TabIndex = 10;
            this.btnNavReports.Tag = "reports";
            this.btnNavReports.Text = "   Crystal Reports & Export";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.White;
            this.headerPanel.Controls.Add(this.lblModuleTitle);
            this.headerPanel.Controls.Add(this.lblRecruiterBadge);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(248, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.headerPanel.Size = new System.Drawing.Size(1092, 62);
            this.headerPanel.TabIndex = 1;
            // 
            // lblModuleTitle
            // 
            this.lblModuleTitle.AutoSize = true;
            this.lblModuleTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModuleTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblModuleTitle.Location = new System.Drawing.Point(22, 17);
            this.lblModuleTitle.Name = "lblModuleTitle";
            this.lblModuleTitle.Size = new System.Drawing.Size(316, 28);
            this.lblModuleTitle.TabIndex = 0;
            this.lblModuleTitle.Text = "Executive Recruitment Dashboard";
            // 
            // lblRecruiterBadge
            // 
            this.lblRecruiterBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRecruiterBadge.AutoSize = true;
            this.lblRecruiterBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecruiterBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblRecruiterBadge.Location = new System.Drawing.Point(840, 22);
            this.lblRecruiterBadge.Name = "lblRecruiterBadge";
            this.lblRecruiterBadge.Size = new System.Drawing.Size(228, 17);
            this.lblRecruiterBadge.TabIndex = 1;
            this.lblRecruiterBadge.Text = "Signed in: Elena Vance (Senior Recruiter)";
            this.lblRecruiterBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // contentHostPanel
            // 
            this.contentHostPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.contentHostPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentHostPanel.Location = new System.Drawing.Point(248, 62);
            this.contentHostPanel.Name = "contentHostPanel";
            this.contentHostPanel.Padding = new System.Windows.Forms.Padding(18);
            this.contentHostPanel.Size = new System.Drawing.Size(1092, 758);
            this.contentHostPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1340, 820);
            this.Controls.Add(this.contentHostPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1120, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Recruitment Management System - Visual Studio 2026 (.NET 4.8 x64)";
            this.sidebarPanel.ResumeLayout(false);
            this.brandBox.ResumeLayout(false);
            this.brandBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBrandBadge)).EndInit();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
