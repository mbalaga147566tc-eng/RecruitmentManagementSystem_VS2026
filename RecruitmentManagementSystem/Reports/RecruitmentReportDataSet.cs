using System;
using System.Data;

namespace RecruitmentManagementSystem.Reports
{
    /// <summary>
    /// Strongly-typed DataSet matching RecruitmentReportDataSet.xsd for SAP Crystal Reports data binding.
    /// </summary>
    public class RecruitmentReportDataSet : DataSet
    {
        public DataTable VacancySummary { get; private set; }
        public DataTable ApplicantPipeline { get; private set; }
        public DataTable InterviewEvaluations { get; private set; }
        public DataTable RecruitmentTraceability { get; private set; }

        public RecruitmentReportDataSet()
        {
            DataSetName = "RecruitmentReportDataSet";
            Namespace = "http://tempuri.org/RecruitmentReportDataSet.xsd";

            VacancySummary = BuildVacancySummaryTable();
            ApplicantPipeline = BuildApplicantPipelineTable();
            InterviewEvaluations = BuildInterviewEvaluationsTable();
            RecruitmentTraceability = BuildRecruitmentTraceabilityTable();

            Tables.Add(VacancySummary);
            Tables.Add(ApplicantPipeline);
            Tables.Add(InterviewEvaluations);
            Tables.Add(RecruitmentTraceability);
        }

        private static DataTable BuildVacancySummaryTable()
        {
            var t = new DataTable("VacancySummary");
            t.Columns.Add("VacancyCode", typeof(string));
            t.Columns.Add("JobTitle", typeof(string));
            t.Columns.Add("DepartmentName", typeof(string));
            t.Columns.Add("Location", typeof(string));
            t.Columns.Add("OpeningsCount", typeof(int));
            t.Columns.Add("FilledCount", typeof(int));
            t.Columns.Add("TotalApplicants", typeof(int));
            t.Columns.Add("Status", typeof(string));
            t.Columns.Add("PostedDate", typeof(DateTime));
            return t;
        }

        private static DataTable BuildApplicantPipelineTable()
        {
            var t = new DataTable("ApplicantPipeline");
            t.Columns.Add("ApplicationCode", typeof(string));
            t.Columns.Add("ApplicantName", typeof(string));
            t.Columns.Add("Email", typeof(string));
            t.Columns.Add("JobTitle", typeof(string));
            t.Columns.Add("DepartmentName", typeof(string));
            t.Columns.Add("CurrentStage", typeof(string));
            t.Columns.Add("OverallStatus", typeof(string));
            t.Columns.Add("ExpectedSalary", typeof(decimal));
            t.Columns.Add("AppliedDate", typeof(DateTime));
            return t;
        }

        private static DataTable BuildInterviewEvaluationsTable()
        {
            var t = new DataTable("InterviewEvaluations");
            t.Columns.Add("ApplicationCode", typeof(string));
            t.Columns.Add("ApplicantName", typeof(string));
            t.Columns.Add("JobTitle", typeof(string));
            t.Columns.Add("TechnicalRating", typeof(int));
            t.Columns.Add("CommunicationRating", typeof(int));
            t.Columns.Add("CultureFitRating", typeof(int));
            t.Columns.Add("ProblemSolvingRating", typeof(int));
            t.Columns.Add("CompositeScore", typeof(decimal));
            t.Columns.Add("Recommendation", typeof(string));
            t.Columns.Add("EvaluatedDate", typeof(DateTime));
            return t;
        }

        private static DataTable BuildRecruitmentTraceabilityTable()
        {
            var t = new DataTable("RecruitmentTraceability");
            t.Columns.Add("HistoryId", typeof(int));
            t.Columns.Add("VacancyCode", typeof(string));
            t.Columns.Add("JobTitle", typeof(string));
            t.Columns.Add("ApplicantName", typeof(string));
            t.Columns.Add("ActionType", typeof(string));
            t.Columns.Add("FromStage", typeof(string));
            t.Columns.Add("ToStage", typeof(string));
            t.Columns.Add("OfferedSalary", typeof(decimal));
            t.Columns.Add("PerformedBy", typeof(string));
            t.Columns.Add("PerformedAt", typeof(DateTime));
            t.Columns.Add("Notes", typeof(string));
            return t;
        }
    }
}
