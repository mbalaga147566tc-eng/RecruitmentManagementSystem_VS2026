using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class InterviewsForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _repo = new ApplicationWorkflowRepository();

        public InterviewsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbType.SelectedIndex = 1;
            dtpSchedule.Value = DateTime.Now.AddDays(1);
            btnSchedule.Click += BtnSchedule_Click;
        }

        public InterviewsForm(User currentUser) : this()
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
            UiTheme.StyleDataGridView(gridInterviews);
            UiTheme.AttachStatusBadgeFormatting(gridInterviews, "Status");
            UiTheme.StylePrimaryButton(btnSchedule);
        }

        private void LoadData()
        {
            cmbApplication.DataSource = _repo.GetApplications().Where(a => a.OverallStatus == "Active").ToList();
            cmbApplication.DisplayMember = "DisplaySummary";
            cmbApplication.ValueMember = "ApplicationId";

            gridInterviews.DataSource = _repo.GetInterviews()
                .Select(i => new
                {
                    AppCode = i.ApplicationCode,
                    Applicant = i.ApplicantName,
                    Vacancy = i.JobTitle,
                    Round = "R" + i.RoundNumber + " - " + i.InterviewType,
                    Scheduled = i.ScheduledDate.ToString("yyyy-MM-dd HH:mm"),
                    Interviewer = i.InterviewerName,
                    Venue = i.LocationOrLink,
                    i.Status
                }).ToList();
        }

        private void BtnSchedule_Click(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedValue == null || !ValidationHelper.IsNotEmpty(txtInterviewer.Text))
            {
                MessageBox.Show("Select an application and specify the interviewer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _repo.ScheduleInterview(new Interview
            {
                ApplicationId = (int)cmbApplication.SelectedValue,
                RoundNumber = (int)numRound.Value,
                InterviewType = cmbType.SelectedItem.ToString(),
                ScheduledDate = dtpSchedule.Value,
                DurationMinutes = 45,
                LocationOrLink = txtLocation.Text,
                InterviewerName = txtInterviewer.Text,
                Status = "Scheduled"
            }, _currentUser.UserId);

            LoadData();
            MessageBox.Show("Interview scheduled and recorded in recruitment history.", "Scheduled", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
