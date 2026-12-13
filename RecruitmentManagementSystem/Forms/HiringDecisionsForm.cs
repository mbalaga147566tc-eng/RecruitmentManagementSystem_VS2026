using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class HiringDecisionsForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _repo = new ApplicationWorkflowRepository();

        public HiringDecisionsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbOutcome.SelectedIndex = 1;
            dtpStartDate.Value = DateTime.Today.AddDays(14);
            btnCommit.Click += BtnCommit_Click;
        }

        public HiringDecisionsForm(User currentUser) : this()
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
            UiTheme.StyleDataGridView(gridDecisions);
            UiTheme.AttachStatusBadgeFormatting(gridDecisions, "Outcome");
            UiTheme.StyleSuccessButton(btnCommit);
        }

        private void LoadData()
        {
            cmbApplication.DataSource = _repo.GetApplications().Where(a => a.OverallStatus == "Active").ToList();
            cmbApplication.DisplayMember = "DisplaySummary";
            cmbApplication.ValueMember = "ApplicationId";

            gridDecisions.DataSource = _repo.GetRecruitmentHistory()
                .Where(h => h.ActionType.StartsWith("Hiring Decision") || h.ToStage == "Hired" || h.ToStage == "Offer")
                .Select(h => new
                {
                    Date = h.PerformedAt.ToString("yyyy-MM-dd HH:mm"),
                    Vacancy = h.VacancyCode + " - " + h.JobTitle,
                    Applicant = h.ApplicantName,
                    Outcome = h.ToStage,
                    Salary = h.OfferedSalary.HasValue ? h.OfferedSalary.Value.ToString("N2") : "-",
                    StartDate = h.ProposedStartDate.HasValue ? h.ProposedStartDate.Value.ToString("yyyy-MM-dd") : "-",
                    ApprovedBy = h.PerformedByName
                }).ToList();
        }

        private void BtnCommit_Click(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedValue == null)
                return;

            string outcome = cmbOutcome.SelectedItem.ToString();
            decimal? salary = (outcome == "Offer" || outcome == "Hired") ? numOfferedSalary.Value : (decimal?)null;
            DateTime? start = (outcome == "Offer" || outcome == "Hired") ? dtpStartDate.Value.Date : (DateTime?)null;

            _repo.RecordHiringDecision((int)cmbApplication.SelectedValue, outcome, salary, start, txtDecisionNotes.Text, _currentUser.UserId);
            txtDecisionNotes.Clear();
            LoadData();
            MessageBox.Show("Final decision (" + outcome + ") committed atomically.", "Decision Recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
