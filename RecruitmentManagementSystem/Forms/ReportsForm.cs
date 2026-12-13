using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using RecruitmentManagementSystem.Data;
using RecruitmentManagementSystem.Helpers;
using RecruitmentManagementSystem.Models;
using RecruitmentManagementSystem.Reports;

namespace RecruitmentManagementSystem.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly User _currentUser;
        private readonly ReportRepository _reportRepo = new ReportRepository();
        private RecruitmentReportDataSet _latestDataSet;
        private DataTable _activeTable;

        public ReportsForm()
        {
            InitializeComponent();
            if (UiTheme.IsDesignMode(this))
                return;

            ApplyRuntimeTheme();
            cmbReportType.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddMonths(-2);
            dtpTo.Value = DateTime.Today;
            btnGenerate.Click += (s, e) => GenerateReport();
            btnPrint.Click += (s, e) => previewBrowser.ShowPrintDialog();
            btnExportCsv.Click += BtnExportCsv_Click;
        }

        public ReportsForm(User currentUser) : this()
        {
            if (UiTheme.IsDesignMode(this))
                return;

            _currentUser = currentUser;
            GenerateReport();
        }

        private void ApplyRuntimeTheme()
        {
            UiTheme.ApplyCardStyle(toolbarCard);
            UiTheme.ApplyCardStyle(viewerCard);
            UiTheme.StylePrimaryButton(btnGenerate);
            UiTheme.StyleSecondaryButton(btnPrint);
            UiTheme.StyleSuccessButton(btnExportCsv);
        }

        private void GenerateReport()
        {
            _latestDataSet = _reportRepo.BuildReportDataSet(dtpFrom.Value, dtpTo.Value);

            string title = cmbReportType.SelectedItem.ToString();
            switch (cmbReportType.SelectedIndex)
            {
                case 0:
                    _activeTable = _latestDataSet.VacancySummary;
                    break;
                case 1:
                    _activeTable = _latestDataSet.ApplicantPipeline;
                    break;
                case 2:
                    _activeTable = _latestDataSet.InterviewEvaluations;
                    break;
                default:
                    _activeTable = _latestDataSet.RecruitmentTraceability;
                    break;
            }

            string author = _currentUser != null ? _currentUser.FullName : "Recruiter";
            string html = ReportHtmlPreviewBuilder.BuildHtmlReport(
                title, _activeTable, author, dtpFrom.Value, dtpTo.Value);
            previewBrowser.DocumentText = html;
        }

        private void BtnExportCsv_Click(object sender, EventArgs e)
        {
            if (_activeTable == null)
                return;

            using (var sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = _activeTable.TableName + "_" + DateTime.Now.ToString("yyyyMMdd") + ".csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                var sb = new StringBuilder();
                for (int i = 0; i < _activeTable.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    sb.Append("\"").Append(_activeTable.Columns[i].ColumnName).Append("\"");
                }
                sb.AppendLine();

                foreach (DataRow row in _activeTable.Rows)
                {
                    for (int i = 0; i < _activeTable.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(",");
                        string cell = Convert.ToString(row[i]).Replace("\"", "\"\"");
                        sb.Append("\"").Append(cell).Append("\"");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Report exported to " + sfd.FileName, "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
