-- ============================================================================
-- Recruitment Management System - MySQL 8.0+ / MySQL Workbench Schema
-- Target Engine: MySQL 8.0+ (localhost:3306)
-- ============================================================================

CREATE DATABASE IF NOT EXISTS `recruitment_management_db`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `recruitment_management_db`;

-- 1. Users (Authenticated Recruiter / HR Admin Accounts)
CREATE TABLE IF NOT EXISTS `Users` (
    `UserId`       INT          NOT NULL AUTO_INCREMENT,
    `Username`     VARCHAR(50)  NOT NULL,
    `PasswordHash` VARCHAR(128) NOT NULL,
    `FullName`     VARCHAR(120) NOT NULL,
    `Email`        VARCHAR(150) NOT NULL,
    `Role`         VARCHAR(40)  NOT NULL DEFAULT 'Recruiter',
    `IsActive`     TINYINT(1)   NOT NULL DEFAULT 1,
    `CreatedAt`    DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`UserId`),
    UNIQUE KEY `UQ_Users_Username` (`Username`),
    UNIQUE KEY `UQ_Users_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 2. Departments (Normalized Organizational Units)
CREATE TABLE IF NOT EXISTS `Departments` (
    `DepartmentId`   INT          NOT NULL AUTO_INCREMENT,
    `DepartmentCode` VARCHAR(20)  NOT NULL,
    `DepartmentName` VARCHAR(100) NOT NULL,
    `DepartmentHead` VARCHAR(120) NOT NULL,
    `IsActive`       TINYINT(1)   NOT NULL DEFAULT 1,
    PRIMARY KEY (`DepartmentId`),
    UNIQUE KEY `UQ_Departments_Code` (`DepartmentCode`),
    UNIQUE KEY `UQ_Departments_Name` (`DepartmentName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. JobVacancies (Open & Historical Job Requisitions)
CREATE TABLE IF NOT EXISTS `JobVacancies` (
    `VacancyId`      INT            NOT NULL AUTO_INCREMENT,
    `VacancyCode`    VARCHAR(30)    NOT NULL,
    `JobTitle`       VARCHAR(140)   NOT NULL,
    `DepartmentId`   INT            NOT NULL,
    `EmploymentType` VARCHAR(40)    NOT NULL DEFAULT 'Full-Time',
    `Location`       VARCHAR(120)   NOT NULL,
    `SalaryMin`      DECIMAL(12,2)  NOT NULL DEFAULT 0.00,
    `SalaryMax`      DECIMAL(12,2)  NOT NULL DEFAULT 0.00,
    `OpeningsCount`  INT            NOT NULL DEFAULT 1,
    `FilledCount`    INT            NOT NULL DEFAULT 0,
    `Status`         VARCHAR(30)    NOT NULL DEFAULT 'Open',
    `Description`    TEXT           NULL,
    `PostedDate`     DATE           NOT NULL,
    `ClosingDate`    DATE           NULL,
    `CreatedBy`      INT            NOT NULL,
    PRIMARY KEY (`VacancyId`),
    UNIQUE KEY `UQ_JobVacancies_Code` (`VacancyCode`),
    CONSTRAINT `CHK_JobVacancies_Openings` CHECK (`OpeningsCount` >= 1),
    CONSTRAINT `CHK_JobVacancies_Filled`   CHECK (`FilledCount` >= 0),
    CONSTRAINT `CHK_JobVacancies_Status`   CHECK (`Status` IN ('Draft', 'Open', 'On Hold', 'Filled', 'Closed')),
    CONSTRAINT `FK_JobVacancies_Departments` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments` (`DepartmentId`),
    CONSTRAINT `FK_JobVacancies_Users`       FOREIGN KEY (`CreatedBy`)    REFERENCES `Users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 4. VacancyRequirements (Normalized Per-Vacancy Qualifications & Skills)
CREATE TABLE IF NOT EXISTS `VacancyRequirements` (
    `RequirementId`   INT          NOT NULL AUTO_INCREMENT,
    `VacancyId`       INT          NOT NULL,
    `Category`        VARCHAR(50)  NOT NULL DEFAULT 'Technical Skill',
    `RequirementText` VARCHAR(300) NOT NULL,
    `IsMandatory`     TINYINT(1)   NOT NULL DEFAULT 1,
    `SortOrder`       INT          NOT NULL DEFAULT 1,
    PRIMARY KEY (`RequirementId`),
    CONSTRAINT `FK_VacancyRequirements_JobVacancies`
        FOREIGN KEY (`VacancyId`) REFERENCES `JobVacancies` (`VacancyId`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 5. Applicants (Master Candidate Profiles)
CREATE TABLE IF NOT EXISTS `Applicants` (
    `ApplicantId`       INT          NOT NULL AUTO_INCREMENT,
    `ApplicantCode`     VARCHAR(30)  NOT NULL,
    `FirstName`         VARCHAR(80)  NOT NULL,
    `LastName`          VARCHAR(80)  NOT NULL,
    `Email`             VARCHAR(150) NOT NULL,
    `Phone`             VARCHAR(40)  NOT NULL,
    `Address`           VARCHAR(250) NULL,
    `HighestEducation`  VARCHAR(120) NOT NULL,
    `YearsOfExperience` DECIMAL(4,1) NOT NULL DEFAULT 0.0,
    `CurrentPosition`   VARCHAR(120) NULL,
    `SkillsSummary`     VARCHAR(500) NULL,
    `ResumeNotes`       TEXT         NULL,
    `CreatedAt`         DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`ApplicantId`),
    UNIQUE KEY `UQ_Applicants_Code` (`ApplicantCode`),
    UNIQUE KEY `UQ_Applicants_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 6. JobApplications (Candidate-to-Vacancy Application Pipeline)
CREATE TABLE IF NOT EXISTS `JobApplications` (
    `ApplicationId`       INT           NOT NULL AUTO_INCREMENT,
    `ApplicationCode`     VARCHAR(30)   NOT NULL,
    `VacancyId`           INT           NOT NULL,
    `ApplicantId`         INT           NOT NULL,
    `AppliedDate`         DATE          NOT NULL,
    `SourceChannel`       VARCHAR(60)   NOT NULL DEFAULT 'Careers Portal',
    `CurrentStage`        VARCHAR(40)   NOT NULL DEFAULT 'Applied',
    `OverallStatus`       VARCHAR(30)   NOT NULL DEFAULT 'Active',
    `ExpectedSalary`      DECIMAL(12,2) NULL,
    `AssignedRecruiterId` INT           NOT NULL,
    `LastUpdated`         DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (`ApplicationId`),
    UNIQUE KEY `UQ_JobApplications_Code` (`ApplicationCode`),
    UNIQUE KEY `UQ_JobApplications_Vacancy_Applicant` (`VacancyId`, `ApplicantId`),
    CONSTRAINT `CHK_JobApplications_Stage`  CHECK (`CurrentStage` IN ('Applied', 'Screening', 'Interview', 'Evaluation', 'Offer', 'Hired', 'Rejected', 'Withdrawn')),
    CONSTRAINT `CHK_JobApplications_Status` CHECK (`OverallStatus` IN ('Active', 'Hired', 'Rejected', 'Withdrawn')),
    CONSTRAINT `FK_JobApplications_JobVacancies` FOREIGN KEY (`VacancyId`)           REFERENCES `JobVacancies` (`VacancyId`),
    CONSTRAINT `FK_JobApplications_Applicants`   FOREIGN KEY (`ApplicantId`)         REFERENCES `Applicants` (`ApplicantId`),
    CONSTRAINT `FK_JobApplications_Users`        FOREIGN KEY (`AssignedRecruiterId`) REFERENCES `Users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 7. ApplicationScreenings (Initial Resume & Qualification Screening)
CREATE TABLE IF NOT EXISTS `ApplicationScreenings` (
    `ScreeningId`        INT          NOT NULL AUTO_INCREMENT,
    `ApplicationId`      INT          NOT NULL,
    `ScreenedBy`         INT          NOT NULL,
    `ScreenedDate`       DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `QualificationScore` INT          NOT NULL,
    `ExperienceScore`    INT          NOT NULL,
    `SkillsMatchScore`   INT          NOT NULL,
    `Remarks`            VARCHAR(600) NULL,
    `Decision`           VARCHAR(30)  NOT NULL,
    PRIMARY KEY (`ScreeningId`),
    CONSTRAINT `CHK_Screenings_Qual`     CHECK (`QualificationScore` BETWEEN 1 AND 100),
    CONSTRAINT `CHK_Screenings_Exp`      CHECK (`ExperienceScore` BETWEEN 1 AND 100),
    CONSTRAINT `CHK_Screenings_Skills`   CHECK (`SkillsMatchScore` BETWEEN 1 AND 100),
    CONSTRAINT `CHK_Screenings_Decision` CHECK (`Decision` IN ('Shortlisted', 'Hold', 'Rejected')),
    CONSTRAINT `FK_ApplicationScreenings_Applications` FOREIGN KEY (`ApplicationId`) REFERENCES `JobApplications` (`ApplicationId`),
    CONSTRAINT `FK_ApplicationScreenings_Users`        FOREIGN KEY (`ScreenedBy`)    REFERENCES `Users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 8. Interviews (Scheduled Interview Rounds)
CREATE TABLE IF NOT EXISTS `Interviews` (
    `InterviewId`     INT          NOT NULL AUTO_INCREMENT,
    `ApplicationId`   INT          NOT NULL,
    `RoundNumber`     INT          NOT NULL DEFAULT 1,
    `InterviewType`   VARCHAR(50)  NOT NULL DEFAULT 'Technical Panel',
    `ScheduledDate`   DATETIME     NOT NULL,
    `DurationMinutes` INT          NOT NULL DEFAULT 45,
    `LocationOrLink`  VARCHAR(200) NOT NULL,
    `InterviewerName` VARCHAR(120) NOT NULL,
    `Status`          VARCHAR(30)  NOT NULL DEFAULT 'Scheduled',
    `Notes`           VARCHAR(500) NULL,
    PRIMARY KEY (`InterviewId`),
    CONSTRAINT `CHK_Interviews_Status` CHECK (`Status` IN ('Scheduled', 'Completed', 'Rescheduled', 'Cancelled', 'No-Show')),
    CONSTRAINT `FK_Interviews_JobApplications` FOREIGN KEY (`ApplicationId`) REFERENCES `JobApplications` (`ApplicationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 9. ApplicantEvaluations (Structured Post-Interview Rubric Scores)
CREATE TABLE IF NOT EXISTS `ApplicantEvaluations` (
    `EvaluationId`         INT          NOT NULL AUTO_INCREMENT,
    `ApplicationId`        INT          NOT NULL,
    `InterviewId`          INT          NULL,
    `EvaluatedBy`          INT          NOT NULL,
    `EvaluatedDate`        DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `TechnicalRating`      INT          NOT NULL,
    `CommunicationRating`  INT          NOT NULL,
    `CultureFitRating`     INT          NOT NULL,
    `ProblemSolvingRating` INT          NOT NULL,
    `Recommendation`       VARCHAR(40)  NOT NULL,
    `Comments`             VARCHAR(800) NULL,
    PRIMARY KEY (`EvaluationId`),
    CONSTRAINT `CHK_Eval_Tech`    CHECK (`TechnicalRating` BETWEEN 1 AND 5),
    CONSTRAINT `CHK_Eval_Comm`    CHECK (`CommunicationRating` BETWEEN 1 AND 5),
    CONSTRAINT `CHK_Eval_Culture` CHECK (`CultureFitRating` BETWEEN 1 AND 5),
    CONSTRAINT `CHK_Eval_Problem` CHECK (`ProblemSolvingRating` BETWEEN 1 AND 5),
    CONSTRAINT `CHK_Eval_Rec`     CHECK (`Recommendation` IN ('Strong Hire', 'Hire', 'Next Round', 'Hold', 'Do Not Hire')),
    CONSTRAINT `FK_ApplicantEvaluations_Applications` FOREIGN KEY (`ApplicationId`) REFERENCES `JobApplications` (`ApplicationId`),
    CONSTRAINT `FK_ApplicantEvaluations_Interviews`   FOREIGN KEY (`InterviewId`)   REFERENCES `Interviews` (`InterviewId`),
    CONSTRAINT `FK_ApplicantEvaluations_Users`        FOREIGN KEY (`EvaluatedBy`)   REFERENCES `Users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 10. RecruitmentHistory (Immutable Audit & Hiring Decision Ledger)
CREATE TABLE IF NOT EXISTS `RecruitmentHistory` (
    `HistoryId`         INT           NOT NULL AUTO_INCREMENT,
    `ApplicationId`     INT           NULL,
    `VacancyId`         INT           NOT NULL,
    `ApplicantId`       INT           NULL,
    `ActionType`        VARCHAR(50)   NOT NULL,
    `FromStage`         VARCHAR(40)   NULL,
    `ToStage`           VARCHAR(40)   NOT NULL,
    `OfferedSalary`     DECIMAL(12,2) NULL,
    `ProposedStartDate` DATE          NULL,
    `PerformedBy`       INT           NOT NULL,
    `PerformedAt`       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `Notes`             VARCHAR(800)  NULL,
    PRIMARY KEY (`HistoryId`),
    CONSTRAINT `FK_RecruitmentHistory_Applications` FOREIGN KEY (`ApplicationId`) REFERENCES `JobApplications` (`ApplicationId`),
    CONSTRAINT `FK_RecruitmentHistory_JobVacancies` FOREIGN KEY (`VacancyId`)     REFERENCES `JobVacancies` (`VacancyId`),
    CONSTRAINT `FK_RecruitmentHistory_Applicants`   FOREIGN KEY (`ApplicantId`)   REFERENCES `Applicants` (`ApplicantId`),
    CONSTRAINT `FK_RecruitmentHistory_Users`        FOREIGN KEY (`PerformedBy`)   REFERENCES `Users` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
