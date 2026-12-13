namespace RecruitmentManagementSystem.Forms
{
    partial class EvaluationsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel topCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblApp;
        private System.Windows.Forms.ComboBox cmbApplication;
        private System.Windows.Forms.Label lblTech;
        private System.Windows.Forms.NumericUpDown numTech;
        private System.Windows.Forms.Label lblComm;
        private System.Windows.Forms.NumericUpDown numComm;
        private System.Windows.Forms.Label lblCulture;
        private System.Windows.Forms.NumericUpDown numCulture;
        private System.Windows.Forms.Label lblProblem;
        private System.Windows.Forms.NumericUpDown numProblem;
        private System.Windows.Forms.Label lblRecommendation;
        private System.Windows.Forms.ComboBox cmbRecommendation;
        private System.Windows.Forms.Label lblComments;
        private System.Windows.Forms.TextBox txtComments;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView gridEvaluations;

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
            this.txtComments = new System.Windows.Forms.TextBox();
            this.lblComments = new System.Windows.Forms.Label();
            this.cmbRecommendation = new System.Windows.Forms.ComboBox();
            this.lblRecommendation = new System.Windows.Forms.Label();
            this.numProblem = new System.Windows.Forms.NumericUpDown();
            this.lblProblem = new System.Windows.Forms.Label();
            this.numCulture = new System.Windows.Forms.NumericUpDown();
            this.lblCulture = new System.Windows.Forms.Label();
            this.numComm = new System.Windows.Forms.NumericUpDown();
            this.lblComm = new System.Windows.Forms.Label();
            this.numTech = new System.Windows.Forms.NumericUpDown();
            this.lblTech = new System.Windows.Forms.Label();
            this.cmbApplication = new System.Windows.Forms.ComboBox();
            this.lblApp = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.gridCard = new System.Windows.Forms.Panel();
            this.gridEvaluations = new System.Windows.Forms.DataGridView();
            this.topCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProblem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCulture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numComm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTech)).BeginInit();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEvaluations)).BeginInit();
            this.SuspendLayout();
            // 
            // topCard
            // 
            this.topCard.BackColor = System.Drawing.Color.White;
            this.topCard.Controls.Add(this.btnSave);
            this.topCard.Controls.Add(this.txtComments);
            this.topCard.Controls.Add(this.lblComments);
            this.topCard.Controls.Add(this.cmbRecommendation);
            this.topCard.Controls.Add(this.lblRecommendation);
            this.topCard.Controls.Add(this.numProblem);
            this.topCard.Controls.Add(this.lblProblem);
            this.topCard.Controls.Add(this.numCulture);
            this.topCard.Controls.Add(this.lblCulture);
            this.topCard.Controls.Add(this.numComm);
            this.topCard.Controls.Add(this.lblComm);
            this.topCard.Controls.Add(this.numTech);
            this.topCard.Controls.Add(this.lblTech);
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
            this.lblTitle.Size = new System.Drawing.Size(305, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Post-Interview Rubric Evaluation (1 to 5 Scale)";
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
            this.cmbApplication.Size = new System.Drawing.Size(410, 24);
            this.cmbApplication.TabIndex = 2;
            // 
            // lblTech
            // 
            this.lblTech.AutoSize = true;
            this.lblTech.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTech.Location = new System.Drawing.Point(436, 36);
            this.lblTech.Name = "lblTech";
            this.lblTech.Size = new System.Drawing.Size(57, 15);
            this.lblTech.TabIndex = 3;
            this.lblTech.Text = "Tech (1-5)";
            // 
            // numTech
            // 
            this.numTech.Location = new System.Drawing.Point(436, 56);
            this.numTech.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numTech.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTech.Name = "numTech";
            this.numTech.Size = new System.Drawing.Size(75, 24);
            this.numTech.TabIndex = 4;
            this.numTech.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblComm
            // 
            this.lblComm.AutoSize = true;
            this.lblComm.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComm.Location = new System.Drawing.Point(521, 36);
            this.lblComm.Name = "lblComm";
            this.lblComm.Size = new System.Drawing.Size(67, 15);
            this.lblComm.TabIndex = 5;
            this.lblComm.Text = "Comm (1-5)";
            // 
            // numComm
            // 
            this.numComm.Location = new System.Drawing.Point(521, 56);
            this.numComm.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numComm.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numComm.Name = "numComm";
            this.numComm.Size = new System.Drawing.Size(75, 24);
            this.numComm.TabIndex = 6;
            this.numComm.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblCulture
            // 
            this.lblCulture.AutoSize = true;
            this.lblCulture.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCulture.Location = new System.Drawing.Point(606, 36);
            this.lblCulture.Name = "lblCulture";
            this.lblCulture.Size = new System.Drawing.Size(44, 15);
            this.lblCulture.TabIndex = 7;
            this.lblCulture.Text = "Culture";
            // 
            // numCulture
            // 
            this.numCulture.Location = new System.Drawing.Point(606, 56);
            this.numCulture.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numCulture.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCulture.Name = "numCulture";
            this.numCulture.Size = new System.Drawing.Size(75, 24);
            this.numCulture.TabIndex = 8;
            this.numCulture.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblProblem
            // 
            this.lblProblem.AutoSize = true;
            this.lblProblem.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProblem.Location = new System.Drawing.Point(691, 36);
            this.lblProblem.Name = "lblProblem";
            this.lblProblem.Size = new System.Drawing.Size(50, 15);
            this.lblProblem.TabIndex = 9;
            this.lblProblem.Text = "Problem";
            // 
            // numProblem
            // 
            this.numProblem.Location = new System.Drawing.Point(691, 56);
            this.numProblem.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numProblem.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProblem.Name = "numProblem";
            this.numProblem.Size = new System.Drawing.Size(75, 24);
            this.numProblem.TabIndex = 10;
            this.numProblem.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // lblRecommendation
            // 
            this.lblRecommendation.AutoSize = true;
            this.lblRecommendation.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecommendation.Location = new System.Drawing.Point(778, 36);
            this.lblRecommendation.Name = "lblRecommendation";
            this.lblRecommendation.Size = new System.Drawing.Size(130, 15);
            this.lblRecommendation.TabIndex = 11;
            this.lblRecommendation.Text = "Panel Recommendation";
            // 
            // cmbRecommendation
            // 
            this.cmbRecommendation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecommendation.FormattingEnabled = true;
            this.cmbRecommendation.Items.AddRange(new object[] {
            "Strong Hire",
            "Hire",
            "Next Round",
            "Hold",
            "Do Not Hire"});
            this.cmbRecommendation.Location = new System.Drawing.Point(778, 56);
            this.cmbRecommendation.Name = "cmbRecommendation";
            this.cmbRecommendation.Size = new System.Drawing.Size(172, 24);
            this.cmbRecommendation.TabIndex = 12;
            // 
            // lblComments
            // 
            this.lblComments.AutoSize = true;
            this.lblComments.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComments.Location = new System.Drawing.Point(16, 88);
            this.lblComments.Name = "lblComments";
            this.lblComments.Size = new System.Drawing.Size(172, 15);
            this.lblComments.TabIndex = 13;
            this.lblComments.Text = "Evaluation Justification & Notes";
            // 
            // txtComments
            // 
            this.txtComments.Location = new System.Drawing.Point(16, 108);
            this.txtComments.Name = "txtComments";
            this.txtComments.Size = new System.Drawing.Size(750, 24);
            this.txtComments.TabIndex = 14;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(778, 104);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(172, 34);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "Submit Evaluation";
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.gridEvaluations);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(0, 168);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(14);
            this.gridCard.Size = new System.Drawing.Size(1056, 554);
            this.gridCard.TabIndex = 1;
            // 
            // gridEvaluations
            // 
            this.gridEvaluations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEvaluations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEvaluations.Location = new System.Drawing.Point(14, 14);
            this.gridEvaluations.Name = "gridEvaluations";
            this.gridEvaluations.Size = new System.Drawing.Size(1028, 526);
            this.gridEvaluations.TabIndex = 0;
            // 
            // EvaluationsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1056, 722);
            this.Controls.Add(this.gridCard);
            this.Controls.Add(this.topCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EvaluationsForm";
            this.Text = "Applicant Evaluations";
            this.topCard.ResumeLayout(false);
            this.topCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProblem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCulture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numComm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTech)).EndInit();
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEvaluations)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
