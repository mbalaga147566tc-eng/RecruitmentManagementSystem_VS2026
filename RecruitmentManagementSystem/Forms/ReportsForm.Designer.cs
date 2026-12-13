namespace RecruitmentManagementSystem.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel toolbarCard;
        private System.Windows.Forms.Label lblTemplate;
        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Panel viewerCard;
        private System.Windows.Forms.Label lblBanner;
        private System.Windows.Forms.WebBrowser previewBrowser;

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
            this.toolbarCard = new System.Windows.Forms.Panel();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cmbReportType = new System.Windows.Forms.ComboBox();
            this.lblTemplate = new System.Windows.Forms.Label();
            this.viewerCard = new System.Windows.Forms.Panel();
            this.previewBrowser = new System.Windows.Forms.WebBrowser();
            this.lblBanner = new System.Windows.Forms.Label();
            this.toolbarCard.SuspendLayout();
            this.viewerCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.Controls.Add(this.btnExportCsv);
            this.toolbarCard.Controls.Add(this.btnPrint);
            this.toolbarCard.Controls.Add(this.btnGenerate);
            this.toolbarCard.Controls.Add(this.dtpTo);
            this.toolbarCard.Controls.Add(this.lblTo);
            this.toolbarCard.Controls.Add(this.dtpFrom);
            this.toolbarCard.Controls.Add(this.lblFrom);
            this.toolbarCard.Controls.Add(this.cmbReportType);
            this.toolbarCard.Controls.Add(this.lblTemplate);
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarCard.Location = new System.Drawing.Point(0, 0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(16);
            this.toolbarCard.Size = new System.Drawing.Size(1056, 96);
            this.toolbarCard.TabIndex = 0;
            // 
            // lblTemplate
            // 
            this.lblTemplate.AutoSize = true;
            this.lblTemplate.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemplate.Location = new System.Drawing.Point(16, 14);
            this.lblTemplate.Name = "lblTemplate";
            this.lblTemplate.Size = new System.Drawing.Size(193, 15);
            this.lblTemplate.TabIndex = 0;
            this.lblTemplate.Text = "Crystal Report / DataSet Template";
            // 
            // cmbReportType
            // 
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FormattingEnabled = true;
            this.cmbReportType.Items.AddRange(new object[] {
            "1. Job Vacancy Summary Report",
            "2. Applicant Pipeline Status Report",
            "3. Interview Evaluation Matrix",
            "4. Recruitment Audit Traceability Report"});
            this.cmbReportType.Location = new System.Drawing.Point(16, 36);
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Size = new System.Drawing.Size(280, 24);
            this.cmbReportType.TabIndex = 1;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.Location = new System.Drawing.Point(308, 14);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(63, 15);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "From Date";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(308, 36);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(135, 24);
            this.dtpFrom.TabIndex = 3;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.Location = new System.Drawing.Point(455, 14);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(47, 15);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "To Date";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(455, 36);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(135, 24);
            this.dtpTo.TabIndex = 5;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(604, 32);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(145, 34);
            this.btnGenerate.TabIndex = 6;
            this.btnGenerate.Text = "Generate Report";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(759, 32);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(140, 34);
            this.btnPrint.TabIndex = 7;
            this.btnPrint.Text = "Print / Save PDF";
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(909, 32);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(115, 34);
            this.btnExportCsv.TabIndex = 8;
            this.btnExportCsv.Text = "Export CSV";
            // 
            // viewerCard
            // 
            this.viewerCard.BackColor = System.Drawing.Color.White;
            this.viewerCard.Controls.Add(this.previewBrowser);
            this.viewerCard.Controls.Add(this.lblBanner);
            this.viewerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewerCard.Location = new System.Drawing.Point(0, 96);
            this.viewerCard.Name = "viewerCard";
            this.viewerCard.Padding = new System.Windows.Forms.Padding(12);
            this.viewerCard.Size = new System.Drawing.Size(1056, 626);
            this.viewerCard.TabIndex = 1;
            // 
            // previewBrowser
            // 
            this.previewBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewBrowser.Location = new System.Drawing.Point(12, 38);
            this.previewBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.previewBrowser.Name = "previewBrowser";
            this.previewBrowser.Size = new System.Drawing.Size(1032, 576);
            this.previewBrowser.TabIndex = 1;
            // 
            // lblBanner
            // 
            this.lblBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBanner.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(115)))));
            this.lblBanner.Location = new System.Drawing.Point(12, 12);
            this.lblBanner.Name = "lblBanner";
            this.lblBanner.Size = new System.Drawing.Size(1032, 26);
            this.lblBanner.TabIndex = 0;
            this.lblBanner.Text = "Data Source: RecruitmentReportDataSet.xsd (Typed ADO.NET DataSet ready for SAP Crystal Reports SP40 .rpt binding — see CRYSTAL_REPORTS_SETUP_GUIDE.md)";
            // 
            // ReportsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.viewerCard);
            this.Controls.Add(this.toolbarCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReportsForm";
            this.Text = "Crystal Reports & Export";
            this.toolbarCard.ResumeLayout(false);
            this.toolbarCard.PerformLayout();
            this.viewerCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
