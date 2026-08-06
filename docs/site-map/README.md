# Site Maps

```mermaid
flowchart LR

    HR["HR Platform"]

    %% =========================
    %% Dashboard
    %% =========================
    HR --> Dashboard["Dashboard"]

    Dashboard --> DashboardOverview["Dashboard Overview"]
    Dashboard --> TeamDashboard["Team Dashboard"]
    Dashboard --> ExecutiveDashboard["Executive Dashboard"]

    %% =========================
    %% People
    %% =========================
    HR --> People["People"]

    People --> EmployeeDirectory["Employee Directory"]
    EmployeeDirectory --> EmployeeProfile["Employee Profile"]

    People --> OrganizationChart["Organization Chart"]
    People --> Departments["Departments"]
    People --> Positions["Positions"]
    People --> EmployeeDocuments["Employee Documents"]
    People --> CompanyPolicies["Company Policies"]

    %% =========================
    %% Recruitment
    %% =========================
    HR --> Recruitment["Recruitment"]

    Recruitment --> RecruitmentManagement["Recruitment Management"]

    RecruitmentManagement --> RequirementManagement["Requirement Management"]
    RequirementManagement --> AddRequirement["Add Requirement"]

    RecruitmentManagement --> PublicJobAI["Public Job with AI"]

    RecruitmentManagement --> GenerateRecruitmentContentAI["Generate Content Recruitment with AI"]

    RecruitmentManagement --> ApplicantManagement["Applicant Management"]
    ApplicantManagement --> AutoFilterAI["Auto Filter with AI"]
    ApplicantManagement --> TransformCVApplication["Transform CV to Application"]

    RecruitmentManagement --> ScheduleInterview["Schedule Interview"]
    ScheduleInterview --> AddSchedule["Add Schedule"]

    RecruitmentManagement --> ProcessInterviewee["Process Interviewee"]
    ProcessInterviewee --> ApproveInterviewee["Approve"]
    ProcessInterviewee --> RejectInterviewee["Reject"]

    RecruitmentManagement --> ProcessCV["Process CV"]

    Recruitment --> TemplateManagement["Template Management"]
    TemplateManagement --> AddEmailTemplate["Add Email Template"]
    TemplateManagement --> AddJDTemplate["Add JD Template"]

    Recruitment --> Integration["Integration"]
    Integration --> ConfigIntegration["Config Integration"]

    Recruitment --> ProgressManagement["Progress Management"]

    ProgressManagement --> OfferManagement["Offer Management"]
    OfferManagement --> SendOffer["Send Offer"]
    OfferManagement --> GetIntervieweeAcceptance["Get Interviewee Acceptance"]

    ProgressManagement --> OnboardingManagement["Onboarding Management"]
    OnboardingManagement --> SendOnboard["Send Onboard"]

    Recruitment --> ManageMyAccount["Manage My Account"]
    ManageMyAccount --> UpdateInformation["Update Information"]

    %% =========================
    %% Time & Attendance
    %% =========================
    HR --> Time["Time & Attendance"]

    Time --> AttendanceDashboard["Attendance Dashboard"]
    Time --> AttendanceLog["Attendance Log"]
    Time --> LeaveRequests["Leave Requests"]
    Time --> LeaveBalance["Leave Balance"]
    Time --> ShiftSchedule["Shift Schedule"]
    Time --> Clock["Clock In / Clock Out"]

    %% =========================
    %% Tracking
    %% =========================
    HR --> Tracking["Tracking"]

    Tracking --> TimeTracking["Time Tracking"]
    Tracking --> Timesheets["Timesheets"]
    Tracking --> ActivityMonitoring["Activity Monitoring"]
    Tracking --> Screenshots["Screenshots"]
    Tracking --> ProductivityReport["Productivity Report"]
    Tracking --> GPSTracking["GPS Tracking"]

    %% =========================
    %% Projects
    %% =========================
    HR --> Projects["Projects"]

    Projects --> ProjectList["Project List"]
    ProjectList --> ProjectDetails["Project Details"]

    Projects --> TaskBoard["Task Board"]
    Projects --> MyTasks["My Tasks"]
    Projects --> TimesheetApproval["Timesheet Approval"]
    Projects --> ProjectReports["Project Reports"]

    %% =========================
    %% Performance
    %% =========================
    HR --> Performance["Performance"]

    Performance --> Goals["Goals"]
    Performance --> PerformanceReviews["Performance Reviews"]
    Performance --> GiveFeedback["Give Feedback"]
    Performance --> OneOnOne["1-on-1 Meetings"]
    Performance --> PerformanceInsights["Performance Insights"]

    %% =========================
    %% Payroll
    %% =========================
    HR --> Payroll["Payroll"]

    Payroll --> PayrollRun["Payroll Run"]
    Payroll --> Payslips["Payslips"]
    Payroll --> Benefits["Benefits"]
    Payroll --> PayrollReports["Payroll Reports"]

    %% =========================
    %% Reports
    %% =========================
    HR --> Reports["Reports & Analytics"]

    Reports --> ReportsCenter["Reports Center"]
    Reports --> AnalyticsDashboard["Analytics Dashboard"]

    %% =========================
    %% Account
    %% =========================
    HR --> Account["Account & Settings"]

    Account --> MyProfile["My Profile"]
    Account --> SecuritySettings["Security Settings"]

    %% =========================
    %% STYLES
    %% =========================
    classDef root fill:#1E3A8A,color:#FFFFFF,stroke:#172554,stroke-width:3px,font-weight:bold;

    classDef module fill:#DBEAFE,color:#1E3A8A,stroke:#2563EB,stroke-width:2px,font-weight:bold;

    classDef mainScreen fill:#FCE7F3,color:#831843,stroke:#EC4899,stroke-width:2px,font-weight:bold;

    classDef subScreen fill:#FEF3C7,color:#78350F,stroke:#D97706,stroke-width:1.5px,font-weight:bold;

    classDef popup fill:#FFF7D6,color:#78350F,stroke:#F59E0B,stroke-width:1px,stroke-dasharray:5 3;

    classDef detail fill:#FFFFFF,color:#1F2937,stroke:#94A3B8,stroke-width:1px;

    class HR root;

    class Dashboard,People,Recruitment,Time,Tracking,Projects,Performance,Payroll,Reports,Account module;

    %% Dashboard
    class DashboardOverview,TeamDashboard,ExecutiveDashboard subScreen;

    %% People
    class EmployeeDirectory,OrganizationChart,Departments,Positions,EmployeeDocuments,CompanyPolicies subScreen;
    class EmployeeProfile detail;

    %% Recruitment Main Screens
    class RecruitmentDashboard,RecruitmentManagement,TemplateManagement,Integration,ProgressManagement mainScreen;

    %% Recruitment Sub Screens
    class RequirementManagement,PublicJobAI,GenerateRecruitmentContentAI,ApplicantManagement,ScheduleInterview,ProcessInterviewee,ProcessCV subScreen;

    class OfferManagement,OnboardingManagement,ManageMyAccount subScreen;

    %% Recruitment Popups
    class AddRequirement,AutoFilterAI,TransformCVApplication,AddSchedule,ApproveInterviewee,RejectInterviewee popup;

    class AddEmailTemplate,AddJDTemplate,ConfigIntegration popup;

    class SendOffer,GetIntervieweeAcceptance,SendOnboard,UpdateInformation popup;

    %% Time & Attendance
    class AttendanceDashboard,AttendanceLog,LeaveRequests,LeaveBalance,ShiftSchedule,Clock subScreen;

    %% Tracking
    class TimeTracking,Timesheets,ActivityMonitoring,Screenshots,ProductivityReport,GPSTracking subScreen;

    %% Projects
    class ProjectList,TaskBoard,MyTasks,TimesheetApproval,ProjectReports subScreen;
    class ProjectDetails detail;

    %% Performance
    class Goals,PerformanceReviews,GiveFeedback,OneOnOne,PerformanceInsights subScreen;

    %% Payroll
    class PayrollRun,Payslips,Benefits,PayrollReports subScreen;

    %% Reports
    class ReportsCenter,AnalyticsDashboard subScreen;

    %% Account
    class MyProfile,SecuritySettings subScreen;
```

## Dashboard

![Dashboard](../../images/site-maps/dashboard.png)

## People

![People](../../images/site-maps/people.png)

## Recruitment

![Recruitment](../../images/site-maps/recruiment.png)

## Time

![Time](../../images/site-maps/time.png)

## Projects

![Projects](../../images/site-maps/project.png)

## Tracking

![Tracking](../../images/site-maps/tracking.png)

## Performance

![Performance](../../images/site-maps/performance.png)

## Payroll

![Payroll](../../images/site-maps/payroll.png)

## Reports

![Reports](../../images/site-maps/reports.png)

## Administration

![Administration](../../images/site-maps/adminstrator.png)

## My Account

![My Account](../../images/site-maps/my-account.png)
