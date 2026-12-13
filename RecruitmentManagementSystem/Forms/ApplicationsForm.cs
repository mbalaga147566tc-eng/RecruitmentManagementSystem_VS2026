using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class ApplicationsForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _workflowRepo = new ApplicationWorkflowRepository();
        private readonly VacancyRepository _vacancyRepo = new VacancyRepository();
        private readonly ApplicantRepository _applicantRepo = new ApplicantRepository();

        public ApplicationsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            txtAppCode.Text = "APL-2026-" + DateTime.Now.ToString("mmss");
            cmbSource.SelectedIndex = 0;
            cmbStageFilter.SelectedIndex = 0;
            btnSubmit.Click += BtnSubmit_Click;
            cmbStageFilter.SelectedIndexChanged += (s, e) => LoadApplications();
        }

        public ApplicationsForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            LoadLookups();
            LoadApplications();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(topCard);
            UiTheme.ApplyCardStyle(gridCard);
            UiTheme.StyleDataGridView(gridApplications);
            UiTheme.AttachStatusBadgeFormatting(gridApplications, "Stage", "Status");
            UiTheme.StylePrimaryButton(btnSubmit);
        }

        private void LoadLookups()
        {
            cmbVacancy.DataSource = _vacancyRepo.GetAllVacancies("Open");
            cmbVacancy.DisplayMember = "DisplayTitle";
            cmbVacancy.ValueMember = "VacancyId";

            cmbApplicant.DataSource = _applicantRepo.SearchApplicants();
            cmbApplicant.DisplayMember = "DisplayLabel";
            cmbApplicant.ValueMember = "ApplicantId";
        }

        private void LoadApplications()
        {
            string filter = cmbStageFilter.SelectedItem != null ? cmbStageFilter.SelectedItem.ToString() : "All";
            gridApplications.DataSource = _workflowRepo.GetApplications(filter)
                .Select(a => new
                {
                    Code = a.ApplicationCode,
                    Applicant = a.ApplicantName,
                    Vacancy = a.VacancyCode + " - " + a.JobTitle,
                    Department = a.DepartmentName,
                    Stage = a.CurrentStage,
                    Status = a.OverallStatus,
                    Applied = a.AppliedDate.ToString("yyyy-MM-dd"),
                    Source = a.SourceChannel
                }).ToList();
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbVacancy.SelectedValue == null || cmbApplicant.SelectedValue == null)
            {
                MessageBox.Show("Select both an open job vacancy and an applicant.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _workflowRepo.SubmitApplication(new JobApplication
                {
                    ApplicationCode = txtAppCode.Text,
                    VacancyId = (int)cmbVacancy.SelectedValue,
                    ApplicantId = (int)cmbApplicant.SelectedValue,
                    AppliedDate = DateTime.Today,
                    SourceChannel = cmbSource.SelectedItem.ToString(),
                    ExpectedSalary = numExpectedSalary.Value
                }, _currentUser.UserId);

                txtAppCode.Text = "APL-2026-" + DateTime.Now.ToString("mmss");
                LoadApplications();
                MessageBox.Show("Application logged and added to recruitment history.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to submit application: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
