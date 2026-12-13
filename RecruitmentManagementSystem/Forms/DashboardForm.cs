using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _workflowRepo = new ApplicationWorkflowRepository();
        private readonly VacancyRepository _vacancyRepo = new VacancyRepository();

        public DashboardForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
        }

        public DashboardForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            LoadDashboardData();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(cardOpenVacancies);
            UiTheme.ApplyCardStyle(cardActiveApps);
            UiTheme.ApplyCardStyle(cardInterviews);
            UiTheme.ApplyCardStyle(cardHired);
            UiTheme.ApplyCardStyle(leftCard);
            UiTheme.ApplyCardStyle(rightCard);
            UiTheme.StyleDataGridView(gridVacancies);
            UiTheme.StyleDataGridView(gridHistory);
            UiTheme.AttachStatusBadgeFormatting(gridVacancies, "Status");
            UiTheme.AttachStatusBadgeFormatting(gridHistory, "Stage");
        }

        private void LoadDashboardData()
        {
            var metrics = _workflowRepo.GetDashboardMetrics();
            lblOpenVacancies.Text = metrics.OpenVacancies + " (" + metrics.TotalOpenings + " seats)";
            lblActiveApps.Text = metrics.ActiveApplications.ToString();
            lblUpcomingInterviews.Text = metrics.UpcomingInterviews.ToString();
            lblTotalHired.Text = metrics.TotalHired.ToString();

            gridVacancies.DataSource = _vacancyRepo.GetAllVacancies()
                .Select(v => new
                {
                    Code = v.VacancyCode,
                    Title = v.JobTitle,
                    Department = v.DepartmentName,
                    Filled = v.FilledCount + "/" + v.OpeningsCount,
                    v.Status
                }).ToList();

            gridHistory.DataSource = _workflowRepo.GetRecruitmentHistory()
                .Take(15)
                .Select(h => new
                {
                    When = h.PerformedAt.ToString("MM-dd HH:mm"),
                    Action = h.ActionType,
                    Applicant = h.ApplicantName,
                    Vacancy = h.VacancyCode,
                    Stage = h.ToStage
                }).ToList();
        }
    }
}
