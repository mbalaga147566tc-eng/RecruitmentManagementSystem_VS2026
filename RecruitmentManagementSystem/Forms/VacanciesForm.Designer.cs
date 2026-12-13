namespace RecruitmentManagementSystem.Forms
{
    partial class VacanciesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.TableLayoutPanel leftSplit;
        private System.Windows.Forms.Panel vacCard;
        private System.Windows.Forms.Label lblVacHeader;
        private System.Windows.Forms.DataGridView gridVacancies;
        private System.Windows.Forms.Panel reqCard;
        private System.Windows.Forms.Label lblReqHeader;
        private System.Windows.Forms.Panel reqAddBar;
        private System.Windows.Forms.ComboBox cmbReqCategory;
        private System.Windows.Forms.TextBox txtReqText;
        private System.Windows.Forms.CheckBox chkMandatory;
        private System.Windows.Forms.Button btnAddReq;
        private System.Windows.Forms.Button btnDeleteReq;
        private System.Windows.Forms.DataGridView gridRequirements;
        private System.Windows.Forms.Panel editorCard;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.ComboBox cmbDepartment;
        private System.Windows.Forms.Label lblTypeStatus;
        private System.Windows.Forms.ComboBox cmbEmploymentType;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblSalaryOpenings;
        private System.Windows.Forms.NumericUpDown numSalaryMin;
        private System.Windows.Forms.NumericUpDown numSalaryMax;
        private System.Windows.Forms.NumericUpDown numOpenings;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;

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
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.leftSplit = new System.Windows.Forms.TableLayoutPanel();
            this.vacCard = new System.Windows.Forms.Panel();
            this.gridVacancies = new System.Windows.Forms.DataGridView();
            this.lblVacHeader = new System.Windows.Forms.Label();
            this.reqCard = new System.Windows.Forms.Panel();
            this.gridRequirements = new System.Windows.Forms.DataGridView();
            this.reqAddBar = new System.Windows.Forms.Panel();
            this.cmbReqCategory = new System.Windows.Forms.ComboBox();
            this.txtReqText = new System.Windows.Forms.TextBox();
            this.chkMandatory = new System.Windows.Forms.CheckBox();
            this.btnAddReq = new System.Windows.Forms.Button();
            this.btnDeleteReq = new System.Windows.Forms.Button();
            this.lblReqHeader = new System.Windows.Forms.Label();
            this.editorCard = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblDept = new System.Windows.Forms.Label();
            this.cmbDepartment = new System.Windows.Forms.ComboBox();
            this.lblTypeStatus = new System.Windows.Forms.Label();
            this.cmbEmploymentType = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblSalaryOpenings = new System.Windows.Forms.Label();
            this.numSalaryMin = new System.Windows.Forms.NumericUpDown();
            this.numSalaryMax = new System.Windows.Forms.NumericUpDown();
            this.numOpenings = new System.Windows.Forms.NumericUpDown();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.leftSplit.SuspendLayout();
            this.vacCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVacancies)).BeginInit();
            this.reqCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRequirements)).BeginInit();
            this.reqAddBar.SuspendLayout();
            this.editorCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalaryMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalaryMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpenings)).BeginInit();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.layout.Controls.Add(this.leftSplit, 0, 0);
            this.layout.Controls.Add(this.editorCard, 1, 0);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.RowCount = 1;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Size = new System.Drawing.Size(1056, 722);
            this.layout.TabIndex = 0;
            // 
            // leftSplit
            // 
            this.leftSplit.ColumnCount = 1;
            this.leftSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftSplit.Controls.Add(this.vacCard, 0, 0);
            this.leftSplit.Controls.Add(this.reqCard, 0, 1);
            this.leftSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftSplit.Location = new System.Drawing.Point(0, 0);
            this.leftSplit.Margin = new System.Windows.Forms.Padding(0);
            this.leftSplit.Name = "leftSplit";
            this.leftSplit.RowCount = 2;
            this.leftSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.leftSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.leftSplit.Size = new System.Drawing.Size(612, 722);
            this.leftSplit.TabIndex = 0;
            // 
            // vacCard
            // 
            this.vacCard.BackColor = System.Drawing.Color.White;
            this.vacCard.Controls.Add(this.gridVacancies);
            this.vacCard.Controls.Add(this.lblVacHeader);
            this.vacCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vacCard.Location = new System.Drawing.Point(0, 0);
            this.vacCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.vacCard.Name = "vacCard";
            this.vacCard.Padding = new System.Windows.Forms.Padding(14);
            this.vacCard.Size = new System.Drawing.Size(602, 423);
            this.vacCard.TabIndex = 0;
            // 
            // gridVacancies
            // 
            this.gridVacancies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridVacancies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridVacancies.Location = new System.Drawing.Point(14, 42);
            this.gridVacancies.Name = "gridVacancies";
            this.gridVacancies.Size = new System.Drawing.Size(574, 367);
            this.gridVacancies.TabIndex = 1;
            // 
            // lblVacHeader
            // 
            this.lblVacHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVacHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVacHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblVacHeader.Location = new System.Drawing.Point(14, 14);
            this.lblVacHeader.Name = "lblVacHeader";
            this.lblVacHeader.Size = new System.Drawing.Size(574, 28);
            this.lblVacHeader.TabIndex = 0;
            this.lblVacHeader.Text = "Job Vacancies Requisition List";
            // 
            // reqCard
            // 
            this.reqCard.BackColor = System.Drawing.Color.White;
            this.reqCard.Controls.Add(this.gridRequirements);
            this.reqCard.Controls.Add(this.reqAddBar);
            this.reqCard.Controls.Add(this.lblReqHeader);
            this.reqCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reqCard.Location = new System.Drawing.Point(0, 433);
            this.reqCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.reqCard.Name = "reqCard";
            this.reqCard.Padding = new System.Windows.Forms.Padding(14);
            this.reqCard.Size = new System.Drawing.Size(602, 289);
            this.reqCard.TabIndex = 1;
            // 
            // gridRequirements
            // 
            this.gridRequirements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridRequirements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRequirements.Location = new System.Drawing.Point(14, 80);
            this.gridRequirements.Name = "gridRequirements";
            this.gridRequirements.Size = new System.Drawing.Size(574, 195);
            this.gridRequirements.TabIndex = 2;
            // 
            // reqAddBar
            // 
            this.reqAddBar.Controls.Add(this.cmbReqCategory);
            this.reqAddBar.Controls.Add(this.txtReqText);
            this.reqAddBar.Controls.Add(this.chkMandatory);
            this.reqAddBar.Controls.Add(this.btnAddReq);
            this.reqAddBar.Controls.Add(this.btnDeleteReq);
            this.reqAddBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.reqAddBar.Location = new System.Drawing.Point(14, 42);
            this.reqAddBar.Name = "reqAddBar";
            this.reqAddBar.Size = new System.Drawing.Size(574, 38);
            this.reqAddBar.TabIndex = 1;
            // 
            // cmbReqCategory
            // 
            this.cmbReqCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReqCategory.FormattingEnabled = true;
            this.cmbReqCategory.Items.AddRange(new object[] {
            "Technical Skill",
            "Database",
            "Reporting",
            "Education",
            "Experience",
            "Certification"});
            this.cmbReqCategory.Location = new System.Drawing.Point(0, 5);
            this.cmbReqCategory.Name = "cmbReqCategory";
            this.cmbReqCategory.Size = new System.Drawing.Size(112, 24);
            this.cmbReqCategory.TabIndex = 0;
            // 
            // txtReqText
            // 
            this.txtReqText.Location = new System.Drawing.Point(118, 5);
            this.txtReqText.Name = "txtReqText";
            this.txtReqText.Size = new System.Drawing.Size(200, 24);
            this.txtReqText.TabIndex = 1;
            // 
            // chkMandatory
            // 
            this.chkMandatory.AutoSize = true;
            this.chkMandatory.Checked = true;
            this.chkMandatory.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMandatory.Location = new System.Drawing.Point(324, 7);
            this.chkMandatory.Name = "chkMandatory";
            this.chkMandatory.Size = new System.Drawing.Size(86, 21);
            this.chkMandatory.TabIndex = 2;
            this.chkMandatory.Text = "Mandatory";
            this.chkMandatory.UseVisualStyleBackColor = true;
            // 
            // btnAddReq
            // 
            this.btnAddReq.Location = new System.Drawing.Point(414, 2);
            this.btnAddReq.Name = "btnAddReq";
            this.btnAddReq.Size = new System.Drawing.Size(78, 30);
            this.btnAddReq.TabIndex = 3;
            this.btnAddReq.Text = "+ Add";
            // 
            // btnDeleteReq
            // 
            this.btnDeleteReq.Location = new System.Drawing.Point(496, 2);
            this.btnDeleteReq.Name = "btnDeleteReq";
            this.btnDeleteReq.Size = new System.Drawing.Size(76, 30);
            this.btnDeleteReq.TabIndex = 4;
            this.btnDeleteReq.Text = "Remove";
            // 
            // lblReqHeader
            // 
            this.lblReqHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReqHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReqHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblReqHeader.Location = new System.Drawing.Point(14, 14);
            this.lblReqHeader.Name = "lblReqHeader";
            this.lblReqHeader.Size = new System.Drawing.Size(574, 28);
            this.lblReqHeader.TabIndex = 0;
            this.lblReqHeader.Text = "Normalized Vacancy Requirements (Selected Requisition)";
            // 
            // editorCard
            // 
            this.editorCard.BackColor = System.Drawing.Color.White;
            this.editorCard.Controls.Add(this.btnNew);
            this.editorCard.Controls.Add(this.btnSave);
            this.editorCard.Controls.Add(this.txtDescription);
            this.editorCard.Controls.Add(this.lblDescription);
            this.editorCard.Controls.Add(this.numOpenings);
            this.editorCard.Controls.Add(this.numSalaryMax);
            this.editorCard.Controls.Add(this.numSalaryMin);
            this.editorCard.Controls.Add(this.lblSalaryOpenings);
            this.editorCard.Controls.Add(this.txtLocation);
            this.editorCard.Controls.Add(this.lblLocation);
            this.editorCard.Controls.Add(this.cmbStatus);
            this.editorCard.Controls.Add(this.cmbEmploymentType);
            this.editorCard.Controls.Add(this.lblTypeStatus);
            this.editorCard.Controls.Add(this.cmbDepartment);
            this.editorCard.Controls.Add(this.lblDept);
            this.editorCard.Controls.Add(this.txtTitle);
            this.editorCard.Controls.Add(this.lblTitle);
            this.editorCard.Controls.Add(this.txtCode);
            this.editorCard.Controls.Add(this.lblCode);
            this.editorCard.Controls.Add(this.lblFormTitle);
            this.editorCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorCard.Location = new System.Drawing.Point(616, 0);
            this.editorCard.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.editorCard.Name = "editorCard";
            this.editorCard.Padding = new System.Windows.Forms.Padding(18);
            this.editorCard.Size = new System.Drawing.Size(440, 722);
            this.editorCard.TabIndex = 1;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(29)))), ((int)(((byte)(31)))));
            this.lblFormTitle.Location = new System.Drawing.Point(18, 16);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(172, 20);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Create / Edit Job Vacancy";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(18, 50);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(92, 15);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Vacancy Code *";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(18, 70);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(392, 24);
            this.txtCode.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(18, 104);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(62, 15);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Job Title *";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(18, 124);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(392, 24);
            this.txtTitle.TabIndex = 4;
            // 
            // lblDept
            // 
            this.lblDept.AutoSize = true;
            this.lblDept.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDept.Location = new System.Drawing.Point(18, 158);
            this.lblDept.Name = "lblDept";
            this.lblDept.Size = new System.Drawing.Size(82, 15);
            this.lblDept.TabIndex = 5;
            this.lblDept.Text = "Department *";
            // 
            // cmbDepartment
            // 
            this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepartment.FormattingEnabled = true;
            this.cmbDepartment.Location = new System.Drawing.Point(18, 178);
            this.cmbDepartment.Name = "cmbDepartment";
            this.cmbDepartment.Size = new System.Drawing.Size(392, 24);
            this.cmbDepartment.TabIndex = 6;
            // 
            // lblTypeStatus
            // 
            this.lblTypeStatus.AutoSize = true;
            this.lblTypeStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeStatus.Location = new System.Drawing.Point(18, 212);
            this.lblTypeStatus.Name = "lblTypeStatus";
            this.lblTypeStatus.Size = new System.Drawing.Size(156, 15);
            this.lblTypeStatus.TabIndex = 7;
            this.lblTypeStatus.Text = "Employment Type & Status";
            // 
            // cmbEmploymentType
            // 
            this.cmbEmploymentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmploymentType.FormattingEnabled = true;
            this.cmbEmploymentType.Items.AddRange(new object[] {
            "Full-Time",
            "Part-Time",
            "Contract",
            "Internship"});
            this.cmbEmploymentType.Location = new System.Drawing.Point(18, 232);
            this.cmbEmploymentType.Name = "cmbEmploymentType";
            this.cmbEmploymentType.Size = new System.Drawing.Size(190, 24);
            this.cmbEmploymentType.TabIndex = 8;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Open",
            "Draft",
            "On Hold",
            "Filled",
            "Closed"});
            this.cmbStatus.Location = new System.Drawing.Point(218, 232);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(192, 24);
            this.cmbStatus.TabIndex = 9;
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLocation.Location = new System.Drawing.Point(18, 266);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(107, 15);
            this.lblLocation.TabIndex = 10;
            this.lblLocation.Text = "Location / Setup *";
            // 
            // txtLocation
            // 
            this.txtLocation.Location = new System.Drawing.Point(18, 286);
            this.txtLocation.Name = "txtLocation";
            this.txtLocation.Size = new System.Drawing.Size(392, 24);
            this.txtLocation.TabIndex = 11;
            this.txtLocation.Text = "Davao City / Hybrid";
            // 
            // lblSalaryOpenings
            // 
            this.lblSalaryOpenings.AutoSize = true;
            this.lblSalaryOpenings.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalaryOpenings.Location = new System.Drawing.Point(18, 320);
            this.lblSalaryOpenings.Name = "lblSalaryOpenings";
            this.lblSalaryOpenings.Size = new System.Drawing.Size(201, 15);
            this.lblSalaryOpenings.TabIndex = 12;
            this.lblSalaryOpenings.Text = "Salary Min / Salary Max / Openings";
            // 
            // numSalaryMin
            // 
            this.numSalaryMin.DecimalPlaces = 2;
            this.numSalaryMin.Location = new System.Drawing.Point(18, 340);
            this.numSalaryMin.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSalaryMin.Name = "numSalaryMin";
            this.numSalaryMin.Size = new System.Drawing.Size(134, 24);
            this.numSalaryMin.TabIndex = 13;
            this.numSalaryMin.Value = new decimal(new int[] {
            45000,
            0,
            0,
            0});
            // 
            // numSalaryMax
            // 
            this.numSalaryMax.DecimalPlaces = 2;
            this.numSalaryMax.Location = new System.Drawing.Point(160, 340);
            this.numSalaryMax.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSalaryMax.Name = "numSalaryMax";
            this.numSalaryMax.Size = new System.Drawing.Size(134, 24);
            this.numSalaryMax.TabIndex = 14;
            this.numSalaryMax.Value = new decimal(new int[] {
            65000,
            0,
            0,
            0});
            // 
            // numOpenings
            // 
            this.numOpenings.Location = new System.Drawing.Point(302, 340);
            this.numOpenings.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOpenings.Name = "numOpenings";
            this.numOpenings.Size = new System.Drawing.Size(108, 24);
            this.numOpenings.TabIndex = 15;
            this.numOpenings.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.Location = new System.Drawing.Point(18, 376);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(128, 15);
            this.lblDescription.TabIndex = 16;
            this.lblDescription.Text = "Role Summary / Scope";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(18, 396);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(392, 84);
            this.txtDescription.TabIndex = 17;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(18, 496);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 36);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "Save Vacancy";
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(218, 496);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(192, 36);
            this.btnNew.TabIndex = 19;
            this.btnNew.Text = "Clear / New Requisition";
            // 
            // VacanciesForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "VacanciesForm";
            this.Text = "Job Vacancies & Requirements";
            this.layout.ResumeLayout(false);
            this.leftSplit.ResumeLayout(false);
            this.vacCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridVacancies)).EndInit();
            this.reqCard.ResumeLayout(false);
            this.reqAddBar.ResumeLayout(false);
            this.reqAddBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRequirements)).EndInit();
            this.editorCard.ResumeLayout(false);
            this.editorCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalaryMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalaryMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOpenings)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
