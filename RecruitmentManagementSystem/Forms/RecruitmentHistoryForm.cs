using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;

namespace RecruitmentManagementSystem.Forms
{
    public partial class RecruitmentHistoryForm : Form
    {
        private readonly ApplicationWorkflowRepository _repo = new ApplicationWorkflowRepository();

        public RecruitmentHistoryForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            btnFilter.Click += (s, e) => LoadHistory(txtFilter.Text);
            btnClearFilter.Click += (s, e) =>
            {
                txtFilter.Clear();
                LoadHistory();
            };
            LoadHistory();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(card);
            UiTheme.StyleDataGridView(gridHistory);
            UiTheme.StylePrimaryButton(btnFilter);
            UiTheme.StyleSecondaryButton(btnClearFilter);
        }

        private void LoadHistory(string filter = null)
        {
            gridHistory.DataSource = _repo.GetRecruitmentHistory(filter)
                .Select(h => new
                {
                    Id = h.HistoryId,
                    Timestamp = h.PerformedAt.ToString("yyyy-MM-dd HH:mm"),
                    Vacancy = h.VacancyCode + " - " + h.JobTitle,
                    Applicant = h.ApplicantName,
                    Action = h.ActionType,
                    Transition = h.FromStage + " -> " + h.ToStage,
                    Recruiter = h.PerformedByName,
                    h.Notes
                }).ToList();
        }
    }
}
