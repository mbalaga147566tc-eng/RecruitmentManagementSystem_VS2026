namespace RecruitmentManagementSystem.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel kpiGrid;
        private System.Windows.Forms.Panel cardOpenVacancies;
        private System.Windows.Forms.Panel stripeOpenVacancies;
        private System.Windows.Forms.Label lblTitleOpenVacancies;
        private System.Windows.Forms.Label lblOpenVacancies;
        private System.Windows.Forms.Panel cardActiveApps;
        private System.Windows.Forms.Panel stripeActiveApps;
        private System.Windows.Forms.Label lblTitleActiveApps;
        private System.Windows.Forms.Label lblActiveApps;
        private System.Windows.Forms.Panel cardInterviews;
        private System.Windows.Forms.Panel stripeInterviews;
        private System.Windows.Forms.Label lblTitleInterviews;
        private System.Windows.Forms.Label lblUpcomingInterviews;
        private System.Windows.Forms.Panel cardHired;
        private System.Windows.Forms.Panel stripeHired;
        private System.Windows.Forms.Label lblTitleHired;
        private System.Windows.Forms.Label lblTotalHired;
        private System.Windows.Forms.TableLayoutPanel splitPanel;
        private System.Windows.Forms.Panel leftCard;
        private System.Windows.Forms.Label lblLeft;
        private System.Windows.Forms.DataGridView gridVacancies;
        private System.Windows.Forms.Panel rightCard;
        private System.Windows.Forms.Label lblRight;
        private System.Windows.Forms.DataGridView gridHistory;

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
            this.kpiGrid = new System.Windows.Forms.TableLayoutPanel();
            this.cardOpenVacancies = new System.Windows.Forms.Panel();
            this.lblOpenVacancies = new System.Windows.Forms.Label();
            this.lblTitleOpenVacancies = new System.Windows.Forms.Label();
            this.stripeOpenVacancies = new System.Windows.Forms.Panel();
            this.cardActiveApps = new System.Windows.Forms.Panel();
            this.lblActiveApps = new System.Windows.Forms.Label();
            this.lblTitleActiveApps = new System.Windows.Forms.Label();
            this.stripeActiveApps = new System.Windows.Forms.Panel();
            this.cardInterviews = new System.Windows.Forms.Panel();
            this.lblUpcomingInterviews = new System.Windows.Forms.Label();
            this.lblTitleInterviews = new System.Windows.Forms.Label();
            this.stripeInterviews = new System.Windows.Forms.Panel();
            this.cardHired = new System.Windows.Forms.Panel();
            this.lblTotalHired = new System.Windows.Forms.Label();
            this.lblTitleHired = new System.Windows.Forms.Label();
            this.stripeHired = new System.Windows.Forms.Panel();
            this.splitPanel = new System.Windows.Forms.TableLayoutPanel();
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridVacancies = new System.Windows.Forms.DataGridView();
            this.lblLeft = new System.Windows.Forms.Label();
            this.rightCard = new System.Windows.Forms.Panel();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.lblRight = new System.Windows.Forms.Label();
            this.kpiGrid.SuspendLayout();
            this.cardOpenVacancies.SuspendLayout();
            this.cardActiveApps.SuspendLayout();
            this.cardInterviews.SuspendLayout();
            this.cardHired.SuspendLayout();
            this.splitPanel.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVacancies)).BeginInit();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // kpiGrid
            // 
            this.kpiGrid.ColumnCount = 4;
            this.kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kpiGrid.Controls.Add(this.cardOpenVacancies, 0, 0);
            this.kpiGrid.Controls.Add(this.cardActiveApps, 1, 0);
            this.kpiGrid.Controls.Add(this.cardInterviews, 2, 0);
            this.kpiGrid.Controls.Add(this.cardHired, 3, 0);
            this.kpiGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpiGrid.Location = new System.Drawing.Point(0, 0);
            this.kpiGrid.Name = "kpiGrid";
            this.kpiGrid.RowCount = 1;
            this.kpiGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kpiGrid.Size = new System.Drawing.Size(1056, 108);
            this.kpiGrid.TabIndex = 0;
            // 
            // cardOpenVacancies
            // 
            this.cardOpenVacancies.BackColor = System.Drawing.Color.White;
            this.cardOpenVacancies.Controls.Add(this.lblOpenVacancies);
            this.cardOpenVacancies.Controls.Add(this.lblTitleOpenVacancies);
            this.cardOpenVacancies.Controls.Add(this.stripeOpenVacancies);
            this.cardOpenVacancies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOpenVacancies.Location = new System.Drawing.Point(0, 0);
            this.cardOpenVacancies.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.cardOpenVacancies.Name = "cardOpenVacancies";
            this.cardOpenVacancies.Size = new System.Drawing.Size(254, 108);
            this.cardOpenVacancies.TabIndex = 0;
            // 
            // lblOpenVacancies
            // 
            this.lblOpenVacancies.AutoSize = true;
            this.lblOpenVacancies.Font = new System.Drawing.Font("Segoe UI Semibold", 18.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOpenVacancies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblOpenVacancies.Location = new System.Drawing.Point(18, 42);
            this.lblOpenVacancies.Name = "lblOpenVacancies";
            this.lblOpenVacancies.Size = new System.Drawing.Size(29, 35);
            this.lblOpenVacancies.TabIndex = 2;
            this.lblOpenVacancies.Text = "0";
            // 
            // lblTitleOpenVacancies
            // 
            this.lblTitleOpenVacancies.AutoSize = true;
            this.lblTitleOpenVacancies.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleOpenVacancies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblTitleOpenVacancies.Location = new System.Drawing.Point(18, 16);
            this.lblTitleOpenVacancies.Name = "lblTitleOpenVacancies";
            this.lblTitleOpenVacancies.Size = new System.Drawing.Size(123, 13);
            this.lblTitleOpenVacancies.TabIndex = 1;
            this.lblTitleOpenVacancies.Text = "OPEN JOB VACANCIES";
            // 
            // stripeOpenVacancies
            // 
            this.stripeOpenVacancies.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.stripeOpenVacancies.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripeOpenVacancies.Location = new System.Drawing.Point(0, 0);
            this.stripeOpenVacancies.Name = "stripeOpenVacancies";
            this.stripeOpenVacancies.Size = new System.Drawing.Size(4, 108);
            this.stripeOpenVacancies.TabIndex = 0;
            // 
            // cardActiveApps
            // 
            this.cardActiveApps.BackColor = System.Drawing.Color.White;
            this.cardActiveApps.Controls.Add(this.lblActiveApps);
            this.cardActiveApps.Controls.Add(this.lblTitleActiveApps);
            this.cardActiveApps.Controls.Add(this.stripeActiveApps);
            this.cardActiveApps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardActiveApps.Location = new System.Drawing.Point(269, 0);
            this.cardActiveApps.Margin = new System.Windows.Forms.Padding(5, 0, 10, 0);
            this.cardActiveApps.Name = "cardActiveApps";
            this.cardActiveApps.Size = new System.Drawing.Size(249, 108);
            this.cardActiveApps.TabIndex = 1;
            // 
            // lblActiveApps
            // 
            this.lblActiveApps.AutoSize = true;
            this.lblActiveApps.Font = new System.Drawing.Font("Segoe UI Semibold", 18.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveApps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblActiveApps.Location = new System.Drawing.Point(18, 42);
            this.lblActiveApps.Name = "lblActiveApps";
            this.lblActiveApps.Size = new System.Drawing.Size(29, 35);
            this.lblActiveApps.TabIndex = 2;
            this.lblActiveApps.Text = "0";
            // 
            // lblTitleActiveApps
            // 
            this.lblTitleActiveApps.AutoSize = true;
            this.lblTitleActiveApps.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleActiveApps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblTitleActiveApps.Location = new System.Drawing.Point(18, 16);
            this.lblTitleActiveApps.Name = "lblTitleActiveApps";
            this.lblTitleActiveApps.Size = new System.Drawing.Size(121, 13);
            this.lblTitleActiveApps.TabIndex = 1;
            this.lblTitleActiveApps.Text = "ACTIVE APPLICATIONS";
            // 
            // stripeActiveApps
            // 
            this.stripeActiveApps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.stripeActiveApps.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripeActiveApps.Location = new System.Drawing.Point(0, 0);
            this.stripeActiveApps.Name = "stripeActiveApps";
            this.stripeActiveApps.Size = new System.Drawing.Size(4, 108);
            this.stripeActiveApps.TabIndex = 0;
            // 
            // cardInterviews
            // 
            this.cardInterviews.BackColor = System.Drawing.Color.White;
            this.cardInterviews.Controls.Add(this.lblUpcomingInterviews);
            this.cardInterviews.Controls.Add(this.lblTitleInterviews);
            this.cardInterviews.Controls.Add(this.stripeInterviews);
            this.cardInterviews.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardInterviews.Location = new System.Drawing.Point(533, 0);
            this.cardInterviews.Margin = new System.Windows.Forms.Padding(5, 0, 10, 0);
            this.cardInterviews.Name = "cardInterviews";
            this.cardInterviews.Size = new System.Drawing.Size(249, 108);
            this.cardInterviews.TabIndex = 2;
            // 
            // lblUpcomingInterviews
            // 
            this.lblUpcomingInterviews.AutoSize = true;
            this.lblUpcomingInterviews.Font = new System.Drawing.Font("Segoe UI Semibold", 18.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpcomingInterviews.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblUpcomingInterviews.Location = new System.Drawing.Point(18, 42);
            this.lblUpcomingInterviews.Name = "lblUpcomingInterviews";
            this.lblUpcomingInterviews.Size = new System.Drawing.Size(29, 35);
            this.lblUpcomingInterviews.TabIndex = 2;
            this.lblUpcomingInterviews.Text = "0";
            // 
            // lblTitleInterviews
            // 
            this.lblTitleInterviews.AutoSize = true;
            this.lblTitleInterviews.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleInterviews.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblTitleInterviews.Location = new System.Drawing.Point(18, 16);
            this.lblTitleInterviews.Name = "lblTitleInterviews";
            this.lblTitleInterviews.Size = new System.Drawing.Size(134, 13);
            this.lblTitleInterviews.TabIndex = 1;
            this.lblTitleInterviews.Text = "SCHEDULED INTERVIEWS";
            // 
            // stripeInterviews
            // 
            this.stripeInterviews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.stripeInterviews.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripeInterviews.Location = new System.Drawing.Point(0, 0);
            this.stripeInterviews.Name = "stripeInterviews";
            this.stripeInterviews.Size = new System.Drawing.Size(4, 108);
            this.stripeInterviews.TabIndex = 0;
            // 
            // cardHired
            // 
            this.cardHired.BackColor = System.Drawing.Color.White;
            this.cardHired.Controls.Add(this.lblTotalHired);
            this.cardHired.Controls.Add(this.lblTitleHired);
            this.cardHired.Controls.Add(this.stripeHired);
            this.cardHired.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHired.Location = new System.Drawing.Point(797, 0);
            this.cardHired.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.cardHired.Name = "cardHired";
            this.cardHired.Size = new System.Drawing.Size(259, 108);
            this.cardHired.TabIndex = 3;
            // 
            // lblTotalHired
            // 
            this.lblTotalHired.AutoSize = true;
            this.lblTotalHired.Font = new System.Drawing.Font("Segoe UI Semibold", 18.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHired.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblTotalHired.Location = new System.Drawing.Point(18, 42);
            this.lblTotalHired.Name = "lblTotalHired";
            this.lblTotalHired.Size = new System.Drawing.Size(29, 35);
            this.lblTotalHired.TabIndex = 2;
            this.lblTotalHired.Text = "0";
            // 
            // lblTitleHired
            // 
            this.lblTitleHired.AutoSize = true;
            this.lblTitleHired.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleHired.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblTitleHired.Location = new System.Drawing.Point(18, 16);
            this.lblTitleHired.Name = "lblTitleHired";
            this.lblTitleHired.Size = new System.Drawing.Size(103, 13);
            this.lblTitleHired.TabIndex = 1;
            this.lblTitleHired.Text = "CONFIRMED HIRES";
            // 
            // stripeHired
            // 
            this.stripeHired.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(142)))), ((int)(((byte)(62)))));
            this.stripeHired.Dock = System.Windows.Forms.DockStyle.Left;
            this.stripeHired.Location = new System.Drawing.Point(0, 0);
            this.stripeHired.Name = "stripeHired";
            this.stripeHired.Size = new System.Drawing.Size(4, 108);
            this.stripeHired.TabIndex = 0;
            // 
            // splitPanel
            // 
            this.splitPanel.ColumnCount = 2;
            this.splitPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.splitPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.splitPanel.Controls.Add(this.leftCard, 0, 0);
            this.splitPanel.Controls.Add(this.rightCard, 1, 0);
            this.splitPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPanel.Location = new System.Drawing.Point(0, 108);
            this.splitPanel.Name = "splitPanel";
            this.splitPanel.RowCount = 1;
            this.splitPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.splitPanel.Size = new System.Drawing.Size(1056, 614);
            this.splitPanel.TabIndex = 1;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.Controls.Add(this.gridVacancies);
            this.leftCard.Controls.Add(this.lblLeft);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 14);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 14, 8, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(14);
            this.leftCard.Size = new System.Drawing.Size(541, 600);
            this.leftCard.TabIndex = 0;
            // 
            // gridVacancies
            // 
            this.gridVacancies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridVacancies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridVacancies.Location = new System.Drawing.Point(14, 44);
            this.gridVacancies.Name = "gridVacancies";
            this.gridVacancies.Size = new System.Drawing.Size(513, 542);
            this.gridVacancies.TabIndex = 1;
            // 
            // lblLeft
            // 
            this.lblLeft.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLeft.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblLeft.Location = new System.Drawing.Point(14, 14);
            this.lblLeft.Name = "lblLeft";
            this.lblLeft.Size = new System.Drawing.Size(513, 30);
            this.lblLeft.TabIndex = 0;
            this.lblLeft.Text = "Active Job Requisitions & Fill Progress";
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.Controls.Add(this.gridHistory);
            this.rightCard.Controls.Add(this.lblRight);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(557, 14);
            this.rightCard.Margin = new System.Windows.Forms.Padding(8, 14, 0, 0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(14);
            this.rightCard.Size = new System.Drawing.Size(499, 600);
            this.rightCard.TabIndex = 1;
            // 
            // gridHistory
            // 
            this.gridHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.Location = new System.Drawing.Point(14, 44);
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.Size = new System.Drawing.Size(471, 542);
            this.gridHistory.TabIndex = 1;
            // 
            // lblRight
            // 
            this.lblRight.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRight.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblRight.Location = new System.Drawing.Point(14, 14);
            this.lblRight.Name = "lblRight";
            this.lblRight.Size = new System.Drawing.Size(471, 30);
            this.lblRight.TabIndex = 0;
            this.lblRight.Text = "Recent Recruitment Audit Trail";
            // 
            // DashboardForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.splitPanel);
            this.Controls.Add(this.kpiGrid);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "DashboardForm";
            this.Text = "Dashboard";
            this.kpiGrid.ResumeLayout(false);
            this.cardOpenVacancies.ResumeLayout(false);
            this.cardOpenVacancies.PerformLayout();
            this.cardActiveApps.ResumeLayout(false);
            this.cardActiveApps.PerformLayout();
            this.cardInterviews.ResumeLayout(false);
            this.cardInterviews.PerformLayout();
            this.cardHired.ResumeLayout(false);
            this.cardHired.PerformLayout();
            this.splitPanel.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridVacancies)).EndInit();
            this.rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
