using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class ScreeningForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _repo = new ApplicationWorkflowRepository();

        public ScreeningForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbDecision.SelectedIndex = 0;
            btnSave.Click += BtnSave_Click;
        }

        public ScreeningForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            LoadData();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(topCard);
            UiTheme.ApplyCardStyle(gridCard);
            UiTheme.StyleDataGridView(gridScreenings);
            UiTheme.AttachStatusBadgeFormatting(gridScreenings, "Decision");
            UiTheme.StylePrimaryButton(btnSave);
        }

        private void LoadData()
        {
            var activeApps = _repo.GetApplications()
                .Where(a => a.OverallStatus == "Active")
                .ToList();
            cmbApplication.DataSource = activeApps;
            cmbApplication.DisplayMember = "DisplaySummary";
            cmbApplication.ValueMember = "ApplicationId";

            gridScreenings.DataSource = _repo.GetScreenings()
                .Select(s => new
                {
                    AppCode = s.ApplicationCode,
                    Applicant = s.ApplicantName,
                    Vacancy = s.JobTitle,
                    AvgScore = s.AverageScore + "%",
                    s.Decision,
                    ScreenedBy = s.ScreenedByName,
                    Date = s.ScreenedDate.ToString("yyyy-MM-dd")
                }).ToList();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedValue == null)
                return;

            _repo.RecordScreening(new ApplicationScreening
            {
                ApplicationId = (int)cmbApplication.SelectedValue,
                QualificationScore = (int)numQual.Value,
                ExperienceScore = (int)numExp.Value,
                SkillsMatchScore = (int)numSkills.Value,
                Decision = cmbDecision.SelectedItem.ToString(),
                Remarks = txtRemarks.Text
            }, _currentUser.UserId);

            txtRemarks.Clear();
            LoadData();
            MessageBox.Show("Screening outcome saved and workflow updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
