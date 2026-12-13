using System;
using System.Drawing;
using System.Windows.Forms;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private Button _activeNavButton;
        private Form _activeChildForm;

        public MainForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
        }

        public MainForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            if (_currentUser != null)
            {
                lblRecruiterBadge.Text = "Signed in: " + _currentUser.FullName + " (" + _currentUser.Role + ")";
            }

            SetActiveNav(btnNavDashboard);
            NavigateTo("Executive Recruitment Dashboard", new DashboardForm(_currentUser));
        }

        private void ApplyRuntimeTheme()
        {
            picBrandBadge.Image = IconFactory.CreateBrandBadge(28);
            UiTheme.ApplyRightDivider(sidebarPanel);
            UiTheme.ApplyBottomDivider(brandBox);
            UiTheme.ApplyBottomDivider(headerPanel);

            Button[] navButtons = new Button[]
            {
                btnNavDashboard,
                btnNavVacancies,
                btnNavApplicants,
                btnNavApplications,
                btnNavScreening,
                btnNavInterviews,
                btnNavEvaluations,
                btnNavHiring,
                btnNavHistory,
                btnNavReports
            };

            foreach (Button btn in navButtons)
            {
                string key = Convert.ToString(btn.Tag);
                btn.Image = IconFactory.CreateNavGlyph(key, UiTheme.TextSecondary, 16);
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.BackColor = UiTheme.SidebarBg;
                btn.ForeColor = UiTheme.TextPrimary;
                btn.Font = UiTheme.BodyFont;
                btn.Cursor = Cursors.Hand;

                Button captured = btn;
                captured.MouseEnter += (s, e) =>
                {
                    if (captured != _activeNavButton)
                        captured.BackColor = UiTheme.SidebarHover;
                };
                captured.MouseLeave += (s, e) =>
                {
                    if (captured != _activeNavButton)
                        captured.BackColor = UiTheme.SidebarBg;
                };
                captured.Click += NavButton_Click;
            }
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null)
                return;

            SetActiveNav(btn);
            string key = Convert.ToString(btn.Tag);

            switch (key)
            {
                case "dashboard":
                    NavigateTo("Executive Recruitment Dashboard", new DashboardForm(_currentUser));
                    break;
                case "vacancies":
                    NavigateTo("Job Vacancies & Requirements", new VacanciesForm(_currentUser));
                    break;
                case "applicants":
                    NavigateTo("Applicants Directory", new ApplicantsForm(_currentUser));
                    break;
                case "applications":
                    NavigateTo("Job Applications Pipeline", new ApplicationsForm(_currentUser));
                    break;
                case "screening":
                    NavigateTo("Initial Qualification Screening", new ScreeningForm(_currentUser));
                    break;
                case "interviews":
                    NavigateTo("Interview Scheduling", new InterviewsForm(_currentUser));
                    break;
                case "evaluations":
                    NavigateTo("Applicant Rubric Evaluations", new EvaluationsForm(_currentUser));
                    break;
                case "hiring":
                    NavigateTo("Hiring & Offer Decisions", new HiringDecisionsForm(_currentUser));
                    break;
                case "history":
                    NavigateTo("Recruitment History & Audit Ledger", new RecruitmentHistoryForm());
                    break;
                case "reports":
                    NavigateTo("Crystal Reports & Export", new ReportsForm(_currentUser));
                    break;
            }
        }

        private void SetActiveNav(Button btn)
        {
            if (_activeNavButton != null)
            {
                string prevKey = Convert.ToString(_activeNavButton.Tag);
                _activeNavButton.BackColor = UiTheme.SidebarBg;
                _activeNavButton.ForeColor = UiTheme.TextPrimary;
                _activeNavButton.Font = UiTheme.BodyFont;
                _activeNavButton.Image = IconFactory.CreateNavGlyph(prevKey, UiTheme.TextSecondary, 16);
            }

            _activeNavButton = btn;
            string activeKey = Convert.ToString(_activeNavButton.Tag);
            _activeNavButton.BackColor = UiTheme.SidebarActiveBg;
            _activeNavButton.ForeColor = UiTheme.SidebarActiveFg;
            _activeNavButton.Font = UiTheme.BoldBodyFont;
            _activeNavButton.Image = IconFactory.CreateNavGlyph(activeKey, UiTheme.SidebarActiveFg, 16);
        }

        private void NavigateTo(string title, Form childForm)
        {
            lblModuleTitle.Text = title;

            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
            }

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            contentHostPanel.Controls.Clear();
            contentHostPanel.Controls.Add(childForm);
            childForm.Show();
        }
    }
}
