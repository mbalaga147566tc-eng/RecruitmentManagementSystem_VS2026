namespace RecruitmentManagementSystem.Forms
{
    partial class ApplicantsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Panel leftCard;
        private System.Windows.Forms.Panel searchBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnResetSearch;
        private System.Windows.Forms.DataGridView gridApplicants;
        private System.Windows.Forms.Panel rightCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEducation;
        private System.Windows.Forms.TextBox txtEducation;
        private System.Windows.Forms.Label lblExpPos;
        private System.Windows.Forms.NumericUpDown numExperience;
        private System.Windows.Forms.TextBox txtCurrentPos;
        private System.Windows.Forms.Label lblSkills;
        private System.Windows.Forms.TextBox txtSkills;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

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
            this.leftCard = new System.Windows.Forms.Panel();
            this.gridApplicants = new System.Windows.Forms.DataGridView();
            this.searchBar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnResetSearch = new System.Windows.Forms.Button();
            this.rightCard = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtSkills = new System.Windows.Forms.TextBox();
            this.lblSkills = new System.Windows.Forms.Label();
            this.txtCurrentPos = new System.Windows.Forms.TextBox();
            this.numExperience = new System.Windows.Forms.NumericUpDown();
            this.lblExpPos = new System.Windows.Forms.Label();
            this.txtEducation = new System.Windows.Forms.TextBox();
            this.lblEducation = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.layout.SuspendLayout();
            this.leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridApplicants)).BeginInit();
            this.searchBar.SuspendLayout();
            this.rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExperience)).BeginInit();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 2;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.layout.Controls.Add(this.leftCard, 0, 0);
            this.layout.Controls.Add(this.rightCard, 1, 0);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.RowCount = 1;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Size = new System.Drawing.Size(1056, 722);
            this.layout.TabIndex = 0;
            // 
            // leftCard
            // 
            this.leftCard.BackColor = System.Drawing.Color.White;
            this.leftCard.Controls.Add(this.gridApplicants);
            this.leftCard.Controls.Add(this.searchBar);
            this.leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftCard.Location = new System.Drawing.Point(0, 0);
            this.leftCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.leftCard.Name = "leftCard";
            this.leftCard.Padding = new System.Windows.Forms.Padding(14);
            this.leftCard.Size = new System.Drawing.Size(602, 722);
            this.leftCard.TabIndex = 0;
            // 
            // gridApplicants
            // 
            this.gridApplicants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridApplicants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridApplicants.Location = new System.Drawing.Point(14, 56);
            this.gridApplicants.Name = "gridApplicants";
            this.gridApplicants.Size = new System.Drawing.Size(574, 652);
            this.gridApplicants.TabIndex = 1;
            // 
            // searchBar
            // 
            this.searchBar.Controls.Add(this.txtSearch);
            this.searchBar.Controls.Add(this.btnSearch);
            this.searchBar.Controls.Add(this.btnResetSearch);
            this.searchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchBar.Location = new System.Drawing.Point(14, 14);
            this.searchBar.Name = "searchBar";
            this.searchBar.Size = new System.Drawing.Size(574, 42);
            this.searchBar.TabIndex = 0;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(0, 6);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(316, 24);
            this.txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(324, 3);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(140, 32);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search Candidates";
            // 
            // btnResetSearch
            // 
            this.btnResetSearch.Location = new System.Drawing.Point(472, 3);
            this.btnResetSearch.Name = "btnResetSearch";
            this.btnResetSearch.Size = new System.Drawing.Size(84, 32);
            this.btnResetSearch.TabIndex = 2;
            this.btnResetSearch.Text = "Reset";
            // 
            // rightCard
            // 
            this.rightCard.BackColor = System.Drawing.Color.White;
            this.rightCard.Controls.Add(this.btnClear);
            this.rightCard.Controls.Add(this.btnSave);
            this.rightCard.Controls.Add(this.txtNotes);
            this.rightCard.Controls.Add(this.lblNotes);
            this.rightCard.Controls.Add(this.txtSkills);
            this.rightCard.Controls.Add(this.lblSkills);
            this.rightCard.Controls.Add(this.txtCurrentPos);
            this.rightCard.Controls.Add(this.numExperience);
            this.rightCard.Controls.Add(this.lblExpPos);
            this.rightCard.Controls.Add(this.txtEducation);
            this.rightCard.Controls.Add(this.lblEducation);
            this.rightCard.Controls.Add(this.txtPhone);
            this.rightCard.Controls.Add(this.lblPhone);
            this.rightCard.Controls.Add(this.txtEmail);
            this.rightCard.Controls.Add(this.lblEmail);
            this.rightCard.Controls.Add(this.txtLastName);
            this.rightCard.Controls.Add(this.lblLastName);
            this.rightCard.Controls.Add(this.txtFirstName);
            this.rightCard.Controls.Add(this.lblFirstName);
            this.rightCard.Controls.Add(this.txtCode);
            this.rightCard.Controls.Add(this.lblCode);
            this.rightCard.Controls.Add(this.lblTitle);
            this.rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightCard.Location = new System.Drawing.Point(616, 0);
            this.rightCard.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.rightCard.Name = "rightCard";
            this.rightCard.Padding = new System.Windows.Forms.Padding(18);
            this.rightCard.Size = new System.Drawing.Size(440, 722);
            this.rightCard.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(18, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(161, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Applicant Profile Editor";
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.Location = new System.Drawing.Point(18, 46);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(101, 15);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Applicant Code *";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(18, 65);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(392, 24);
            this.txtCode.TabIndex = 2;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(18, 96);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(74, 15);
            this.lblFirstName.TabIndex = 3;
            this.lblFirstName.Text = "First Name *";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(18, 115);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(392, 24);
            this.txtFirstName.TabIndex = 4;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(18, 146);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(73, 15);
            this.lblLastName.TabIndex = 5;
            this.lblLastName.Text = "Last Name *";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(18, 165);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(392, 24);
            this.txtLastName.TabIndex = 6;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(18, 196);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(91, 15);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email Address *";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(18, 215);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(392, 24);
            this.txtEmail.TabIndex = 8;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(18, 246);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(96, 15);
            this.lblPhone.TabIndex = 9;
            this.lblPhone.Text = "Phone Number *";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(18, 265);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(392, 24);
            this.txtPhone.TabIndex = 10;
            this.txtPhone.Text = "+63-917-";
            // 
            // lblEducation
            // 
            this.lblEducation.AutoSize = true;
            this.lblEducation.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEducation.Location = new System.Drawing.Point(18, 296);
            this.lblEducation.Name = "lblEducation";
            this.lblEducation.Size = new System.Drawing.Size(113, 15);
            this.lblEducation.TabIndex = 11;
            this.lblEducation.Text = "Highest Education *";
            // 
            // txtEducation
            // 
            this.txtEducation.Location = new System.Drawing.Point(18, 315);
            this.txtEducation.Name = "txtEducation";
            this.txtEducation.Size = new System.Drawing.Size(392, 24);
            this.txtEducation.TabIndex = 12;
            this.txtEducation.Text = "BS Information Technology";
            // 
            // lblExpPos
            // 
            this.lblExpPos.AutoSize = true;
            this.lblExpPos.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpPos.Location = new System.Drawing.Point(18, 346);
            this.lblExpPos.Name = "lblExpPos";
            this.lblExpPos.Size = new System.Drawing.Size(214, 15);
            this.lblExpPos.TabIndex = 13;
            this.lblExpPos.Text = "Experience (Years) & Current Position";
            // 
            // numExperience
            // 
            this.numExperience.DecimalPlaces = 1;
            this.numExperience.Location = new System.Drawing.Point(18, 365);
            this.numExperience.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numExperience.Name = "numExperience";
            this.numExperience.Size = new System.Drawing.Size(110, 24);
            this.numExperience.TabIndex = 14;
            this.numExperience.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // txtCurrentPos
            // 
            this.txtCurrentPos.Location = new System.Drawing.Point(136, 365);
            this.txtCurrentPos.Name = "txtCurrentPos";
            this.txtCurrentPos.Size = new System.Drawing.Size(274, 24);
            this.txtCurrentPos.TabIndex = 15;
            // 
            // lblSkills
            // 
            this.lblSkills.AutoSize = true;
            this.lblSkills.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSkills.Location = new System.Drawing.Point(18, 398);
            this.lblSkills.Name = "lblSkills";
            this.lblSkills.Size = new System.Drawing.Size(121, 15);
            this.lblSkills.TabIndex = 16;
            this.lblSkills.Text = "Core Skills Summary";
            // 
            // txtSkills
            // 
            this.txtSkills.Location = new System.Drawing.Point(18, 417);
            this.txtSkills.Name = "txtSkills";
            this.txtSkills.Size = new System.Drawing.Size(392, 24);
            this.txtSkills.TabIndex = 17;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNotes.Location = new System.Drawing.Point(18, 450);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(151, 15);
            this.lblNotes.TabIndex = 18;
            this.lblNotes.Text = "Resume Highlights / Notes";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(18, 469);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(392, 66);
            this.txtNotes.TabIndex = 19;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(18, 548);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(190, 36);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Save Applicant";
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(218, 548);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(192, 36);
            this.btnClear.TabIndex = 21;
            this.btnClear.Text = "New Applicant";
            // 
            // ApplicantsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ApplicantsForm";
            this.Text = "Applicants Directory";
            this.layout.ResumeLayout(false);
            this.leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridApplicants)).EndInit();
            this.searchBar.ResumeLayout(false);
            this.searchBar.PerformLayout();
            this.rightCard.ResumeLayout(false);
            this.rightCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numExperience)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
