using System;

namespace RecruitmentManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentCode { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentHead { get; set; }
        public bool IsActive { get; set; }

        public override string ToString()
        {
            return DepartmentCode + " - " + DepartmentName;
        }
    }

    public class JobVacancy
    {
        public int VacancyId { get; set; }
        public string VacancyCode { get; set; }
        public string JobTitle { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EmploymentType { get; set; }
        public string Location { get; set; }
        public decimal SalaryMin { get; set; }
        public decimal SalaryMax { get; set; }
        public int OpeningsCount { get; set; }
        public int FilledCount { get; set; }
        public string Status { get; set; }
        public string Description { get; set; }
        public DateTime PostedDate { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int CreatedBy { get; set; }

        public string DisplayTitle
        {
            get { return VacancyCode + " | " + JobTitle + " (" + DepartmentName + ")"; }
        }
    }

    public class VacancyRequirement
    {
        public int RequirementId { get; set; }
        public int VacancyId { get; set; }
        public string Category { get; set; }
        public string RequirementText { get; set; }
        public bool IsMandatory { get; set; }
        public int SortOrder { get; set; }
    }

    public class Applicant
    {
        public int ApplicantId { get; set; }
        public string ApplicantCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string HighestEducation { get; set; }
        public decimal YearsOfExperience { get; set; }
        public string CurrentPosition { get; set; }
        public string SkillsSummary { get; set; }
        public string ResumeNotes { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName
        {
            get { return (FirstName + " " + LastName).Trim(); }
        }

        public string DisplayLabel
        {
            get { return ApplicantCode + " - " + FullName + " (" + Email + ")"; }
        }
    }

    public class JobApplication
    {
        public int ApplicationId { get; set; }
        public string ApplicationCode { get; set; }
        public int VacancyId { get; set; }
        public string VacancyCode { get; set; }
        public string JobTitle { get; set; }
        public string DepartmentName { get; set; }
        public int ApplicantId { get; set; }
        public string ApplicantCode { get; set; }
        public string ApplicantName { get; set; }
        public string ApplicantEmail { get; set; }
        public DateTime AppliedDate { get; set; }
        public string SourceChannel { get; set; }
        public string CurrentStage { get; set; }
        public string OverallStatus { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public int AssignedRecruiterId { get; set; }
        public DateTime LastUpdated { get; set; }

        public string DisplaySummary
        {
            get { return ApplicationCode + " | " + ApplicantName + " -> " + JobTitle + " [" + CurrentStage + "]"; }
        }
    }

    public class ApplicationScreening
    {
        public int ScreeningId { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationCode { get; set; }
        public string ApplicantName { get; set; }
        public string JobTitle { get; set; }
        public int ScreenedBy { get; set; }
        public string ScreenedByName { get; set; }
        public DateTime ScreenedDate { get; set; }
        public int QualificationScore { get; set; }
        public int ExperienceScore { get; set; }
        public int SkillsMatchScore { get; set; }
        public string Remarks { get; set; }
        public string Decision { get; set; }

        public decimal AverageScore
        {
            get { return Math.Round((QualificationScore + ExperienceScore + SkillsMatchScore) / 3.0m, 1); }
        }
    }

    public class Interview
    {
        public int InterviewId { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationCode { get; set; }
        public string ApplicantName { get; set; }
        public string JobTitle { get; set; }
        public int RoundNumber { get; set; }
        public string InterviewType { get; set; }
        public DateTime ScheduledDate { get; set; }
        public int DurationMinutes { get; set; }
        public string LocationOrLink { get; set; }
        public string InterviewerName { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class ApplicantEvaluation
    {
        public int EvaluationId { get; set; }
        public int ApplicationId { get; set; }
        public string ApplicationCode { get; set; }
        public string ApplicantName { get; set; }
        public string JobTitle { get; set; }
        public int? InterviewId { get; set; }
        public int EvaluatedBy { get; set; }
        public string EvaluatedByName { get; set; }
        public DateTime EvaluatedDate { get; set; }
        public int TechnicalRating { get; set; }
        public int CommunicationRating { get; set; }
        public int CultureFitRating { get; set; }
        public int ProblemSolvingRating { get; set; }
        public string Recommendation { get; set; }
        public string Comments { get; set; }

        public decimal CompositeScore
        {
            get { return Math.Round((TechnicalRating + CommunicationRating + CultureFitRating + ProblemSolvingRating) / 4.0m, 2); }
        }
    }

    public class RecruitmentHistoryEntry
    {
        public int HistoryId { get; set; }
        public int? ApplicationId { get; set; }
        public string ApplicationCode { get; set; }
        public int VacancyId { get; set; }
        public string VacancyCode { get; set; }
        public string JobTitle { get; set; }
        public int? ApplicantId { get; set; }
        public string ApplicantName { get; set; }
        public string ActionType { get; set; }
        public string FromStage { get; set; }
        public string ToStage { get; set; }
        public decimal? OfferedSalary { get; set; }
        public DateTime? ProposedStartDate { get; set; }
        public int PerformedBy { get; set; }
        public string PerformedByName { get; set; }
        public DateTime PerformedAt { get; set; }
        public string Notes { get; set; }
    }

    public class DashboardMetrics
    {
        public int OpenVacancies { get; set; }
        public int TotalOpenings { get; set; }
        public int ActiveApplications { get; set; }
        public int UpcomingInterviews { get; set; }
        public int PendingOffers { get; set; }
        public int TotalHired { get; set; }
    }
}
