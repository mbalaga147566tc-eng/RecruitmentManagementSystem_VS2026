namespace RecruitmentManagementSystem.Forms
{
    partial class ScreeningForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.Label lblQual;
        private System.Windows.Forms.NumericUpDown numQual;
        private System.Windows.Forms.Label lblExp;
        private System.Windows.Forms.NumericUpDown numExp;
        private System.Windows.Forms.Label lblSkills;
        private System.Windows.Forms.NumericUpDown numSkills;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.ComboBox cmbDecision;
        private System.Windows.Forms.Label lblRemarks;
        private System.Windows.Forms.TextBox txtRemarks;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView gridScreenings;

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
            this.btnSave = new System.Windows.Forms.Button();
            this.txtRemarks = new System.Windows.Forms.TextBox();
            this.lblRemarks = new System.Windows.Forms.Label();
            this.cmbDecision = new System.Windows.Forms.ComboBox();
            this.lblDecision = new System.Windows.Forms.Label();
            this.numSkills = new System.Windows.Forms.NumericUpDown();
            this.lblSkills = new System.Windows.Forms.Label();
            this.numExp = new System.Windows.Forms.NumericUpDown();
            this.lblExp = new System.Windows.Forms.Label();
            this.numQual = new System.Windows.Forms.NumericUpDown();
            this.lblQual = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.lblApp = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridScreenings = new System.Windows.Forms.DataGridView();
            this.topCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSkills)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numExp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQual)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridScreenings)).BeginInit();
            this.SuspendLayout();
            // 
            // topCard
            // 
            this.topCard.BackColor = System.Drawing.Color.White;
            this.topCard.Controls.Add(this.btnSave);
            this.topCard.Controls.Add(this.txtRemarks);
            this.topCard.Controls.Add(this.lblRemarks);
            this.topCard.Controls.Add(this.cmbDecision);
            this.topCard.Controls.Add(this.lblDecision);
            this.topCard.Controls.Add(this.numSkills);
            this.topCard.Controls.Add(this.lblSkills);
            this.topCard.Controls.Add(this.numExp);
            this.topCard.Controls.Add(this.lblExp);
            this.topCard.Controls.Add(this.numQual);
            this.topCard.Controls.Add(this.lblQual);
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
            this.lblTitle.Size = new System.Drawing.Size(277, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Initial Qualification & Resume Screening";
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
            this.cmbApplication.Size = new System.Drawing.Size(440, 24);
            this.cmbApplication.TabIndex = 2;
            // 
            // lblQual
            // 
            this.lblQual.AutoSize = true;
            this.lblQual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQual.Location = new System.Drawing.Point(468, 36);
            this.lblQual.Name = "lblQual";
            this.lblQual.Size = new System.Drawing.Size(84, 15);
            this.lblQual.TabIndex = 3;
            this.lblQual.Text = "Qualification %";
            // 
            // numQual
            // 
            this.numQual.Location = new System.Drawing.Point(468, 56);
            this.numQual.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQual.Name = "numQual";
            this.numQual.Size = new System.Drawing.Size(95, 24);
            this.numQual.TabIndex = 4;
            this.numQual.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // lblExp
            // 
            this.lblExp.AutoSize = true;
            this.lblExp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExp.Location = new System.Drawing.Point(575, 36);
            this.lblExp.Name = "lblExp";
            this.lblExp.Size = new System.Drawing.Size(75, 15);
            this.lblExp.TabIndex = 5;
            this.lblExp.Text = "Experience %";
            // 
            // numExp
            // 
            this.numExp.Location = new System.Drawing.Point(575, 56);
            this.numExp.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numExp.Name = "numExp";
            this.numExp.Size = new System.Drawing.Size(95, 24);
            this.numExp.TabIndex = 6;
            this.numExp.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // lblSkills
            // 
            this.lblSkills.AutoSize = true;
            this.lblSkills.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSkills.Location = new System.Drawing.Point(682, 36);
            this.lblSkills.Name = "lblSkills";
            this.lblSkills.Size = new System.Drawing.Size(81, 15);
            this.lblSkills.TabIndex = 7;
            this.lblSkills.Text = "Skills Match %";
            // 
            // numSkills
            // 
            this.numSkills.Location = new System.Drawing.Point(682, 56);
            this.numSkills.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSkills.Name = "numSkills";
            this.numSkills.Size = new System.Drawing.Size(95, 24);
            this.numSkills.TabIndex = 8;
            this.numSkills.Value = new decimal(new int[] {
            85,
            0,
            0,
            0});
            // 
            // lblDecision
            // 
            this.lblDecision.AutoSize = true;
            this.lblDecision.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDecision.Location = new System.Drawing.Point(790, 36);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(103, 15);
            this.lblDecision.TabIndex = 9;
            this.lblDecision.Text = "Screening Decision";
            // 
            // cmbDecision
            // 
            this.cmbDecision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDecision.FormattingEnabled = true;
            this.cmbDecision.Items.AddRange(new object[] {
            "Shortlisted",
            "Hold",
            "Rejected"});
            this.cmbDecision.Location = new System.Drawing.Point(790, 56);
            this.cmbDecision.Name = "cmbDecision";
            this.cmbDecision.Size = new System.Drawing.Size(160, 24);
            this.cmbDecision.TabIndex = 10;
            // 
            // lblRemarks
            // 
            this.lblRemarks.AutoSize = true;
            this.lblRemarks.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemarks.Location = new System.Drawing.Point(16, 88);
            this.lblRemarks.Name = "lblRemarks";
            this.lblRemarks.Size = new System.Drawing.Size(104, 15);
            this.lblRemarks.TabIndex = 11;
            this.lblRemarks.Text = "Screening Remarks";
            // 
            // txtRemarks
            // 
            this.txtRemarks.Location = new System.Drawing.Point(16, 108);
            this.txtRemarks.Name = "txtRemarks";
            this.txtRemarks.Size = new System.Drawing.Size(761, 24);
            this.txtRemarks.TabIndex = 12;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(790, 104);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(160, 34);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Record Screening";
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.gridScreenings);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(14);
            this.gridCard.Size = new System.Drawing.Size(1056, 554);
            this.gridCard.TabIndex = 1;
            // 
            // gridScreenings
            // 
            this.gridScreenings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridScreenings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridScreenings.Location = new System.Drawing.Point(14, 14);
            this.gridScreenings.Name = "gridScreenings";
            this.gridScreenings.Size = new System.Drawing.Size(1028, 526);
            this.gridScreenings.TabIndex = 0;
            // 
            // ScreeningForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.topCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ScreeningForm";
            this.Text = "Initial Screening";
            this.topCard.ResumeLayout(false);
            this.topCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSkills)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numExp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQual)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridScreenings)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
