using System;
using System.Linq;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class VacanciesForm : Form
    {
        private readonly User _currentUser;
        private readonly VacancyRepository _repo = new VacancyRepository();
        private int _selectedVacancyId;

        public VacanciesForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbReqCategory.SelectedIndex = 0;
            cmbEmploymentType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtCode.Text = "VAC-2026-" + DateTime.Now.ToString("mmss");

            gridVacancies.SelectionChanged += GridVacancies_SelectionChanged;
            btnAddReq.Click += BtnAddReq_Click;
            btnDeleteReq.Click += BtnDeleteReq_Click;
            btnSave.Click += BtnSave_Click;
            btnNew.Click += (s, e) => ClearEditor();
        }

        public VacanciesForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            LoadDepartments();
            LoadVacancies();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(vacCard);
            UiTheme.ApplyCardStyle(reqCard);
            UiTheme.ApplyCardStyle(editorCard);
            UiTheme.StyleDataGridView(gridVacancies);
            UiTheme.StyleDataGridView(gridRequirements);
            UiTheme.AttachStatusBadgeFormatting(gridVacancies, "Status");
            UiTheme.AttachStatusBadgeFormatting(gridRequirements, "Mandatory");
            UiTheme.StylePrimaryButton(btnAddReq);
            UiTheme.StyleSecondaryButton(btnDeleteReq);
            UiTheme.StylePrimaryButton(btnSave);
            UiTheme.StyleSecondaryButton(btnNew);
        }

        private void LoadDepartments()
        {
            cmbDepartment.DataSource = _repo.GetDepartments();
            cmbDepartment.DisplayMember = "DepartmentName";
            cmbDepartment.ValueMember = "DepartmentId";
        }

        private void LoadVacancies()
        {
            var list = _repo.GetAllVacancies();
            gridVacancies.DataSource = list.Select(v => new
            {
                v.VacancyId,
                Code = v.VacancyCode,
                Title = v.JobTitle,
                Department = v.DepartmentName,
                Seats = v.FilledCount + "/" + v.OpeningsCount,
                SalaryRange = v.SalaryMin.ToString("N0") + " - " + v.SalaryMax.ToString("N0"),
                v.Status
            }).ToList();

            if (gridVacancies.Columns["VacancyId"] != null)
                gridVacancies.Columns["VacancyId"].Visible = false;
        }

        private void GridVacancies_SelectionChanged(object sender, EventArgs e)
        {
            if (gridVacancies.CurrentRow == null)
                return;

            int vacancyId = Convert.ToInt32(gridVacancies.CurrentRow.Cells["VacancyId"].Value);
            var vacancy = _repo.GetAllVacancies().FirstOrDefault(v => v.VacancyId == vacancyId);
            if (vacancy == null)
                return;

            _selectedVacancyId = vacancy.VacancyId;
            txtCode.Text = vacancy.VacancyCode;
            txtTitle.Text = vacancy.JobTitle;
            cmbDepartment.SelectedValue = vacancy.DepartmentId;
            cmbEmploymentType.SelectedItem = vacancy.EmploymentType;
            cmbStatus.SelectedItem = vacancy.Status;
            txtLocation.Text = vacancy.Location;
            numSalaryMin.Value = vacancy.SalaryMin;
            numSalaryMax.Value = vacancy.SalaryMax;
            numOpenings.Value = vacancy.OpeningsCount;
            txtDescription.Text = vacancy.Description;

            LoadRequirements(_selectedVacancyId);
        }

        private void LoadRequirements(int vacancyId)
        {
            var reqs = _repo.GetRequirementsByVacancy(vacancyId);
            gridRequirements.DataSource = reqs.Select(r => new
            {
                r.RequirementId,
                r.Category,
                Requirement = r.RequirementText,
                Mandatory = r.IsMandatory ? "Yes" : "Preferred"
            }).ToList();

            if (gridRequirements.Columns["RequirementId"] != null)
                gridRequirements.Columns["RequirementId"].Visible = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidationHelper.IsNotEmpty(txtCode.Text) || !ValidationHelper.IsNotEmpty(txtTitle.Text) || !ValidationHelper.IsNotEmpty(txtLocation.Text))
            {
                MessageBox.Show("Vacancy Code, Job Title, and Location are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidationHelper.IsValidSalaryRange(numSalaryMin.Value, numSalaryMax.Value))
            {
                MessageBox.Show("Maximum salary must be greater than or equal to minimum salary.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var vacancy = new JobVacancy
            {
                VacancyId = _selectedVacancyId,
                VacancyCode = txtCode.Text,
                JobTitle = txtTitle.Text,
                DepartmentId = (int)cmbDepartment.SelectedValue,
                EmploymentType = cmbEmploymentType.SelectedItem.ToString(),
                Location = txtLocation.Text,
                SalaryMin = numSalaryMin.Value,
                SalaryMax = numSalaryMax.Value,
                OpeningsCount = (int)numOpenings.Value,
                Status = cmbStatus.SelectedItem.ToString(),
                Description = txtDescription.Text,
                PostedDate = DateTime.Today
            };

            _selectedVacancyId = _repo.SaveVacancy(vacancy, _currentUser.UserId);
            LoadVacancies();
            MessageBox.Show("Job vacancy saved and logged to recruitment history.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAddReq_Click(object sender, EventArgs e)
        {
            if (_selectedVacancyId == 0)
            {
                MessageBox.Show("Select or save a job vacancy first before adding requirements.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidationHelper.IsNotEmpty(txtReqText.Text))
                return;

            _repo.AddRequirement(new VacancyRequirement
            {
                VacancyId = _selectedVacancyId,
                Category = cmbReqCategory.SelectedItem.ToString(),
                RequirementText = txtReqText.Text.Trim(),
                IsMandatory = chkMandatory.Checked,
                SortOrder = 1
            });
            txtReqText.Clear();
            LoadRequirements(_selectedVacancyId);
        }

        private void BtnDeleteReq_Click(object sender, EventArgs e)
        {
            if (_selectedVacancyId == 0 || gridRequirements.CurrentRow == null)
                return;

            int reqId = Convert.ToInt32(gridRequirements.CurrentRow.Cells["RequirementId"].Value);
            _repo.DeleteRequirement(reqId);
            LoadRequirements(_selectedVacancyId);
        }

        private void ClearEditor()
        {
            _selectedVacancyId = 0;
            txtCode.Text = "VAC-2026-" + DateTime.Now.ToString("mmss");
            txtTitle.Clear();
            txtLocation.Text = "Davao City / Hybrid";
            numSalaryMin.Value = 45000;
            numSalaryMax.Value = 65000;
            numOpenings.Value = 1;
            txtDescription.Clear();
            cmbStatus.SelectedIndex = 0;
        }
    }
}
