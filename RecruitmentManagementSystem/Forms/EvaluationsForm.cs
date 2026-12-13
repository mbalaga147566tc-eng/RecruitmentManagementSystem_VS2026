using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class EvaluationsForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicationWorkflowRepository _repo = new ApplicationWorkflowRepository();

        public EvaluationsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbRecommendation.SelectedIndex = 0;
            btnSave.Click += BtnSave_Click;
        }

        public EvaluationsForm(User currentUser) : this()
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
            UiTheme.StyleDataGridView(gridEvaluations);
            UiTheme.AttachStatusBadgeFormatting(gridEvaluations, "Recommendation");
            UiTheme.StylePrimaryButton(btnSave);
        }

        private void LoadData()
        {
            cmbApplication.DataSource = _repo.GetApplications().Where(a => a.OverallStatus == "Active").ToList();
            cmbApplication.DisplayMember = "DisplaySummary";
            cmbApplication.ValueMember = "ApplicationId";

            gridEvaluations.DataSource = _repo.GetEvaluations()
                .Select(ev => new
                {
                    AppCode = ev.ApplicationCode,
                    Applicant = ev.ApplicantName,
                    Vacancy = ev.JobTitle,
                    Score = ev.CompositeScore + " / 5.00",
                    ev.Recommendation,
                    Evaluator = ev.EvaluatedByName,
                    Date = ev.EvaluatedDate.ToString("yyyy-MM-dd")
                }).ToList();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbApplication.SelectedValue == null)
                return;

            _repo.RecordEvaluation(new ApplicantEvaluation
            {
                ApplicationId = (int)cmbApplication.SelectedValue,
                TechnicalRating = (int)numTech.Value,
                CommunicationRating = (int)numComm.Value,
                CultureFitRating = (int)numCulture.Value,
                ProblemSolvingRating = (int)numProblem.Value,
                Recommendation = cmbRecommendation.SelectedItem.ToString(),
                Comments = txtComments.Text
            }, _currentUser.UserId);

            txtComments.Clear();
            LoadData();
            MessageBox.Show("Applicant evaluation recorded and stage advanced to Evaluation.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
