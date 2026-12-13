using System;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;

namespace RecruitmentManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            btnLogin.Click += BtnLogin_Click;
            btnFillDemo.Click += BtnFillDemo_Click;
        }

        private void ApplyRuntimeTheme()
        {
            picLogo.Image = IconFactory.CreateBrandBadge(30);
            UiTheme.ApplyBottomDivider(panelHeader);
            UiTheme.ApplyCardStyle(panelCard);
            UiTheme.StylePrimaryButton(btnLogin);
            UiTheme.StyleSecondaryButton(btnFillDemo);
        }

        private void BtnFillDemo_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "recruiter";
            txtPassword.Text = "Recruiter@2026";
            lblStatus.Text = string.Empty;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblStatus.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                var user = _userRepo.Authenticate(txtUsername.Text, txtPassword.Text);
                if (user == null)
                {
                    lblStatus.Text = "Invalid recruiter credentials or inactive account.";
                    return;
                }

                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "MySQL error: " + ex.Message;
            }
        }
    }
}
