-- ============================================================================
-- Recruitment Management System - MySQL 8.0+ Initial Realistic Seed Data
-- Default Recruiter Login: username = recruiter | password = Recruiter@2026
-- ============================================================================

USE `recruitment_management_db`;

-- 1. Seed Users (SHA-256('RMS_SALT_2026::Recruiter@2026'))
INSERT INTO `Users` (`UserId`, `Username`, `PasswordHash`, `FullName`, `Email`, `Role`, `IsActive`)
VALUES
    (1, 'recruiter', 'C42708CE14A6A8BA305D1C01BC9B98F94AEEEA363454C96A02D352D8046506EA', 'Elena Vance', 'elena.vance@enterprise-hr.local', 'Senior Recruiter', 1),
    (2, 'hrlead',    'C42708CE14A6A8BA305D1C01BC9B98F94AEEEA363454C96A02D352D8046506EA', 'Marcus Sterling', 'marcus.sterling@enterprise-hr.local', 'Recruitment Lead', 1)
ON DUPLICATE KEY UPDATE
    `PasswordHash` = VALUES(`PasswordHash`),
    `IsActive` = VALUES(`IsActive`);

-- 2. Seed Departments
INSERT IGNORE INTO `Departments` (`DepartmentId`, `DepartmentCode`, `DepartmentName`, `DepartmentHead`, `IsActive`)
VALUES
    (1, 'ENG', 'Software Engineering', 'David Chen', 1),
    (2, 'FIN', 'Finance & Accounting', 'Claire Mendoza', 1),
    (3, 'OPS', 'Enterprise Operations', 'Rafael Navarro', 1),
    (4, 'HRD', 'Human Resources', 'Elena Vance', 1),
    (5, 'DAT', 'Data & Business Intelligence', 'Priya Nair', 1);

-- 3. Seed JobVacancies
INSERT IGNORE INTO `JobVacancies` (`VacancyId`, `VacancyCode`, `JobTitle`, `DepartmentId`, `EmploymentType`, `Location`, `SalaryMin`, `SalaryMax`, `OpeningsCount`, `FilledCount`, `Status`, `Description`, `PostedDate`, `ClosingDate`, `CreatedBy`)
VALUES
    (1, 'VAC-2026-001', 'Senior .NET Desktop & MySQL Developer', 1, 'Full-Time', 'Davao City / Hybrid', 65000.00, 90000.00, 2, 0, 'Open', 'Design and maintain enterprise C# WinForms, MySQL, and Crystal Reports solutions.', DATE_SUB(CURDATE(), INTERVAL 18 DAY), DATE_ADD(CURDATE(), INTERVAL 25 DAY), 1),
    (2, 'VAC-2026-002', 'Business Intelligence Analyst', 5, 'Full-Time', 'Davao City / On-Site', 50000.00, 72000.00, 1, 0, 'Open', 'Develop executive KPI dashboards, SQL data models, and operational reporting suites.', DATE_SUB(CURDATE(), INTERVAL 14 DAY), DATE_ADD(CURDATE(), INTERVAL 20 DAY), 1),
    (3, 'VAC-2026-003', 'Financial Systems Specialist', 2, 'Full-Time', 'Manila / Remote', 55000.00, 78000.00, 1, 1, 'Filled', 'Manage ERP reconciliation, audit controls, and financial reporting workflows.', DATE_SUB(CURDATE(), INTERVAL 30 DAY), DATE_SUB(CURDATE(), INTERVAL 2 DAY), 1),
    (4, 'VAC-2026-004', 'Operations Coordinator', 3, 'Full-Time', 'Davao City / On-Site', 35000.00, 48000.00, 2, 0, 'Open', 'Coordinate vendor logistics, SLA tracking, and branch onboarding workflows.', DATE_SUB(CURDATE(), INTERVAL 9 DAY), DATE_ADD(CURDATE(), INTERVAL 30 DAY), 1);

-- 4. Seed VacancyRequirements
INSERT IGNORE INTO `VacancyRequirements` (`RequirementId`, `VacancyId`, `Category`, `RequirementText`, `IsMandatory`, `SortOrder`)
VALUES
    (1, 1, 'Technical Skill', '4+ years of production C# (.NET Framework / .NET) and WinForms development', 1, 1),
    (2, 1, 'Database', 'Strong MySQL 8 schema design, indexing, and ADO.NET transaction management', 1, 2),
    (3, 1, 'Reporting', 'Experience integrating SAP Crystal Reports with strongly-typed DataSets', 0, 3),
    (4, 2, 'Analytics', 'Proficiency in SQL querying, data warehousing, and KPI report authoring', 1, 1),
    (5, 2, 'Education', 'Bachelor degree in Information Technology, Statistics, or Finance', 1, 2),
    (6, 3, 'Domain', 'CPA or 3+ years in corporate accounting systems and audit compliance', 1, 1),
    (7, 4, 'Operations', '2+ years in operations scheduling, vendor coordination, and MS Excel', 1, 1);

-- 5. Seed Applicants
INSERT IGNORE INTO `Applicants` (`ApplicantId`, `ApplicantCode`, `FirstName`, `LastName`, `Email`, `Phone`, `Address`, `HighestEducation`, `YearsOfExperience`, `CurrentPosition`, `SkillsSummary`, `ResumeNotes`)
VALUES
    (1, 'APP-2026-101', 'Gabriel', 'Santos', 'gabriel.santos@mail.local', '+63-917-555-0101', 'Ecoland, Davao City', 'BS Information Technology', 5.5, 'Senior C# Developer', 'C#, WinForms, MySQL, Crystal Reports, ADO.NET', 'Strong desktop architecture portfolio.'),
    (2, 'APP-2026-102', 'Camille', 'Reyes', 'camille.reyes@mail.local', '+63-917-555-0102', 'Lanang, Davao City', 'BS Computer Science', 4.0, 'Data Analyst', 'MySQL, Power BI, Crystal Reports, Python', 'Built automated KPI packs for logistics.'),
    (3, 'APP-2026-103', 'Lorenzo', 'Bautista', 'lorenzo.bautista@mail.local', '+63-917-555-0103', 'Makati City', 'BS Accountancy (CPA)', 6.0, 'ERP Finance Lead', 'SAP, SQL, Audit Controls, Financial Modeling', 'Hired for Financial Systems Specialist.'),
    (4, 'APP-2026-104', 'Andrea', 'Villanueva', 'andrea.v@mail.local', '+63-917-555-0104', 'Buhangin, Davao City', 'BS Industrial Engineering', 3.0, 'Operations Analyst', 'Process Mapping, SQL, Excel, Vendor SLAs', 'Excellent communication and SLA tracking background.'),
    (5, 'APP-2026-105', 'Kenneth', 'Morales', 'kenneth.morales@mail.local', '+63-917-555-0105', 'Matina, Davao City', 'BS Information Systems', 2.5, '.NET Developer', 'C#, MySQL, Entity Framework, Git', 'Solid mid-level backend and WinForms experience.');

-- 6. Seed JobApplications
INSERT IGNORE INTO `JobApplications` (`ApplicationId`, `ApplicationCode`, `VacancyId`, `ApplicantId`, `AppliedDate`, `SourceChannel`, `CurrentStage`, `OverallStatus`, `ExpectedSalary`, `AssignedRecruiterId`, `LastUpdated`)
VALUES
    (1, 'APL-2026-0001', 1, 1, DATE_SUB(CURDATE(), INTERVAL 15 DAY), 'LinkedIn', 'Evaluation', 'Active', 82000.00, 1, UTC_TIMESTAMP()),
    (2, 'APL-2026-0002', 2, 2, DATE_SUB(CURDATE(), INTERVAL 11 DAY), 'Careers Portal', 'Interview', 'Active', 64000.00, 1, UTC_TIMESTAMP()),
    (3, 'APL-2026-0003', 3, 3, DATE_SUB(CURDATE(), INTERVAL 25 DAY), 'Employee Referral', 'Hired', 'Hired', 74000.00, 1, UTC_TIMESTAMP()),
    (4, 'APL-2026-0004', 4, 4, DATE_SUB(CURDATE(), INTERVAL 6 DAY), 'JobStreet', 'Screening', 'Active', 43000.00, 1, UTC_TIMESTAMP()),
    (5, 'APL-2026-0005', 1, 5, DATE_SUB(CURDATE(), INTERVAL 4 DAY), 'Careers Portal', 'Applied', 'Active', 68000.00, 1, UTC_TIMESTAMP());

-- 7. Seed ApplicationScreenings
INSERT IGNORE INTO `ApplicationScreenings` (`ScreeningId`, `ApplicationId`, `ScreenedBy`, `ScreenedDate`, `QualificationScore`, `ExperienceScore`, `SkillsMatchScore`, `Remarks`, `Decision`)
VALUES
    (1, 1, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 13 DAY), 94, 92, 96, 'Exceeds C# WinForms and Crystal Reports requirements.', 'Shortlisted'),
    (2, 2, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 9 DAY), 88, 85, 90, 'Strong SQL and BI reporting background.', 'Shortlisted'),
    (3, 3, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 22 DAY), 95, 96, 94, 'CPA with direct ERP reconciliation experience.', 'Shortlisted');

-- 8. Seed Interviews
INSERT IGNORE INTO `Interviews` (`InterviewId`, `ApplicationId`, `RoundNumber`, `InterviewType`, `ScheduledDate`, `DurationMinutes`, `LocationOrLink`, `InterviewerName`, `Status`, `Notes`)
VALUES
    (1, 1, 1, 'Technical Panel', DATE_SUB(UTC_TIMESTAMP(), INTERVAL 8 DAY), 60, 'Conference Room B / Teams', 'David Chen', 'Completed', 'Completed live C# & MySQL architecture review.'),
    (2, 2, 1, 'BI Case Study', DATE_ADD(UTC_TIMESTAMP(), INTERVAL 2 DAY), 45, 'Microsoft Teams', 'Priya Nair', 'Scheduled', 'Candidate to present SQL KPI model.'),
    (3, 3, 1, 'Executive Panel', DATE_SUB(UTC_TIMESTAMP(), INTERVAL 16 DAY), 60, 'HQ Boardroom', 'Claire Mendoza', 'Completed', 'Unanimous recommendation to hire.');

-- 9. Seed ApplicantEvaluations
INSERT IGNORE INTO `ApplicantEvaluations` (`EvaluationId`, `ApplicationId`, `InterviewId`, `EvaluatedBy`, `EvaluatedDate`, `TechnicalRating`, `CommunicationRating`, `CultureFitRating`, `ProblemSolvingRating`, `Recommendation`, `Comments`)
VALUES
    (1, 1, 1, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 7 DAY), 5, 5, 4, 5, 'Strong Hire', 'Deep command of ADO.NET transactions, WinForms UI architecture, and Crystal Reports.'),
    (2, 3, 3, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 15 DAY), 5, 5, 5, 5, 'Strong Hire', 'Immediate value for financial audit and ERP workflows.');

-- 10. Seed RecruitmentHistory
INSERT IGNORE INTO `RecruitmentHistory` (`HistoryId`, `ApplicationId`, `VacancyId`, `ApplicantId`, `ActionType`, `FromStage`, `ToStage`, `OfferedSalary`, `ProposedStartDate`, `PerformedBy`, `PerformedAt`, `Notes`)
VALUES
    (1, 1, 1, 1, 'Application Submitted', NULL, 'Applied', NULL, NULL, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 15 DAY), 'Application APL-2026-0001 logged via LinkedIn.'),
    (2, 1, 1, 1, 'Screening Passed', 'Applied', 'Screening', NULL, NULL, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 13 DAY), 'Shortlisted with 94% qualification score.'),
    (3, 1, 1, 1, 'Interview Scheduled', 'Screening', 'Interview', NULL, NULL, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 10 DAY), 'Round 1 Technical Panel scheduled with David Chen.'),
    (4, 1, 1, 1, 'Evaluation Recorded', 'Interview', 'Evaluation', NULL, NULL, 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 7 DAY), 'Rated Strong Hire (4.75/5.00 avg). Ready for offer decision.'),
    (5, 3, 3, 3, 'Hired', 'Offer', 'Hired', 74000.00, DATE_ADD(CURDATE(), INTERVAL 7 DAY), 1, DATE_SUB(UTC_TIMESTAMP(), INTERVAL 12 DAY), 'Offer accepted and signed. Vacancy VAC-2026-003 marked Filled.');
