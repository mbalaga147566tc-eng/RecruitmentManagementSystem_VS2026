using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class ApplicantsForm : Form
    {
        private readonly User _currentUser;
        private readonly ApplicantRepository _repo = new ApplicantRepository();
        private int _selectedApplicantId;

        public ApplicantsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            txtCode.Text = "APP-2026-" + DateTime.Now.ToString("mmss");
            btnSearch.Click += (s, e) => LoadApplicants(txtSearch.Text);
            btnResetSearch.Click += (s, e) =>
            {
                txtSearch.Clear();
                LoadApplicants();
            };
            gridApplicants.SelectionChanged += GridApplicants_SelectionChanged;
            btnSave.Click += BtnSave_Click;
            btnClear.Click += (s, e) => ClearForm();
        }

        public ApplicantsForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            LoadApplicants();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(leftCard);
            UiTheme.ApplyCardStyle(rightCard);
            UiTheme.StyleDataGridView(gridApplicants);
            UiTheme.StylePrimaryButton(btnSearch);
            UiTheme.StyleSecondaryButton(btnResetSearch);
            UiTheme.StylePrimaryButton(btnSave);
            UiTheme.StyleSecondaryButton(btnClear);
        }

        private void LoadApplicants(string query = null)
        {
            var list = _repo.SearchApplicants(query);
            gridApplicants.DataSource = list.Select(a => new
            {
                a.ApplicantId,
                Code = a.ApplicantCode,
                Name = a.FullName,
                a.Email,
                Exp = a.YearsOfExperience + " yrs",
                Skills = a.SkillsSummary
            }).ToList();

            if (gridApplicants.Columns["ApplicantId"] != null)
                gridApplicants.Columns["ApplicantId"].Visible = false;
        }

        private void GridApplicants_SelectionChanged(object sender, EventArgs e)
        {
            if (gridApplicants.CurrentRow == null)
                return;

            int id = Convert.ToInt32(gridApplicants.CurrentRow.Cells["ApplicantId"].Value);
            var applicant = _repo.SearchApplicants().FirstOrDefault(a => a.ApplicantId == id);
            if (applicant == null)
                return;

            _selectedApplicantId = applicant.ApplicantId;
            txtCode.Text = applicant.ApplicantCode;
            txtFirstName.Text = applicant.FirstName;
            txtLastName.Text = applicant.LastName;
            txtEmail.Text = applicant.Email;
            txtPhone.Text = applicant.Phone;
            txtEducation.Text = applicant.HighestEducation;
            numExperience.Value = applicant.YearsOfExperience;
            txtCurrentPos.Text = applicant.CurrentPosition;
            txtSkills.Text = applicant.SkillsSummary;
            txtNotes.Text = applicant.ResumeNotes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsNotEmpty(txtCode.Text) || !ValidationHelper.IsNotEmpty(txtFirstName.Text) ||
                !ValidationHelper.IsNotEmpty(txtLastName.Text) || !ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Applicant Code, First Name, Last Name, and a valid Email are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedApplicantId = _repo.SaveApplicant(new Applicant
            {
                ApplicantId = _selectedApplicantId,
                ApplicantCode = txtCode.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                HighestEducation = txtEducation.Text,
                YearsOfExperience = numExperience.Value,
                CurrentPosition = txtCurrentPos.Text,
                SkillsSummary = txtSkills.Text,
                ResumeNotes = txtNotes.Text
            });

            LoadApplicants();
            MessageBox.Show("Applicant profile saved.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearForm()
        {
            _selectedApplicantId = 0;
            txtCode.Text = "APP-2026-" + DateTime.Now.ToString("mmss");
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Text = "+63-917-";
            txtCurrentPos.Clear();
            txtSkills.Clear();
            txtNotes.Clear();
        }
    }
}
