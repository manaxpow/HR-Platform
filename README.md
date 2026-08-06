# HR Platform Feature Map

```mermaid
flowchart LR

    %% =========================
    %% CENTER
    %% =========================
    HR["HR Platform"]

    %% =========================
    %% LEFT MAIN MODULES
    %% =========================
    PLATFORM["Platform"]
    COMPLIANCE["Compliance"]
    ANALYTICS["Analytics"]
    PAYROLL["Payroll & Benefits"]
    PROJECTS["Projects"]

    PLATFORM --- HR
    COMPLIANCE --- HR
    ANALYTICS --- HR
    PAYROLL --- HR
    PROJECTS --- HR

    %% Platform features
    Integration["Integration"] --- PLATFORM
    Authentication["Authentication"] --- PLATFORM
    Mobile["Mobile"] --- PLATFORM
    Notifications["Notifications"] --- PLATFORM

    %% Compliance features
    ComplianceFeature["Compliance"] --- COMPLIANCE
    Governance["Governance"] --- COMPLIANCE
    Security["Security"] --- COMPLIANCE

    %% Analytics features
    Reporting["Reporting"] --- ANALYTICS
    Dashboards["Dashboards"] --- ANALYTICS
    AnalyticsFeature["Analytics"] --- ANALYTICS

    %% Payroll features
    PayrollFeature["Payroll"] --- PAYROLL
    Benefits["Benefits"] --- PAYROLL
    Compensation["Compensation"] --- PAYROLL

    %% Projects features
    ProjectManagement["Project Management"] --- PROJECTS
    ResourceManagement["Resource Management"] --- PROJECTS
    FinancialControl["Financial Control"] --- PROJECTS

    %% =========================
    %% RIGHT MAIN MODULES
    %% =========================
    CORE["Core HR"]
    RECRUITMENT["Recruitment"]
    TIME["Time & Attendance"]
    TRACKING["Workforce Tracking"]
    PERFORMANCE["Performance"]

    HR --- CORE
    HR --- RECRUITMENT
    HR --- TIME
    HR --- TRACKING
    HR --- PERFORMANCE

    %% Core HR features
    CORE --- Employee["Employee"]
    CORE --- Documents["Documents"]
    CORE --- Organization["Organization"]
    CORE --- EmployeeExperience["Employee Experience"]

    %% Recruitment features
    RECRUITMENT --- Hiring["Hiring"]
    RECRUITMENT --- Communication["Communication"]
    RECRUITMENT --- Onboarding["Onboarding"]

    %% Time features
    TIME --- Attendance["Attendance"]
    TIME --- TimeManagement["Time Management"]
    TIME --- Scheduling["Scheduling"]
    TIME --- Leave["Leave"]

    %% Workforce Tracking features
    TRACKING --- ActivityMonitoring["Activity Monitoring"]
    TRACKING --- ComputerMonitoring["Computer Monitoring"]
    TRACKING --- LocationTracking["Location Tracking"]
    TRACKING --- FieldOperations["Field Operations"]

    %% Performance features
    PERFORMANCE --- Reviews["Reviews"]
    PERFORMANCE --- Goals["Goals"]
    PERFORMANCE --- Coaching["Coaching"]
    PERFORMANCE --- Recognition["Recognition"]
    PERFORMANCE --- Insights["Insights"]

    %% =========================
    %% STYLES
    %% =========================
    classDef center fill:#dbeafe,stroke:#2563eb,stroke-width:2px,color:#111,font-weight:bold;
    classDef platform fill:#5eead4,stroke:#0f766e,color:#111;
    classDef compliance fill:#a7f3d0,stroke:#15803d,color:#111;
    classDef analytics fill:#fdba74,stroke:#ea580c,color:#111;
    classDef payroll fill:#f87171,stroke:#dc2626,color:#111;
    classDef projects fill:#d8b4fe,stroke:#9333ea,color:#111;

    classDef highlight fill:#fef08a,stroke:#b45309,stroke-width:4px,color:#111,font-weight:bold,stroke-dasharray: 5 5;
    classDef core fill:#fca5a5,stroke:#ef4444,color:#111;
    classDef recruitment fill:#fdba74,stroke:#f97316,color:#111;
    classDef time fill:#86efac,stroke:#16a34a,color:#111;
    classDef tracking fill:#67e8f9,stroke:#0891b2,color:#111;
    classDef performance fill:#7dd3fc,stroke:#0284c7,color:#111;

    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111;

    class HR center;

    class PLATFORM platform;
    class COMPLIANCE compliance;
    class ANALYTICS analytics;
    class PAYROLL payroll;
    class PROJECTS projects;

    class CORE highlight;
    class RECRUITMENT recruitment;
    class TIME time;
    class TRACKING highlight;
    class PERFORMANCE performance;

    class Integration,Authentication,Mobile,Notifications feature;
    class ComplianceFeature,Governance,Security feature;
    class Reporting,Dashboards,AnalyticsFeature feature;
    class PayrollFeature,Benefits,Compensation feature;
    class ProjectManagement,ResourceManagement,FinancialControl feature;

    class Employee,Documents,Organization,EmployeeExperience feature;
    class Hiring,Communication,Onboarding feature;
    class Attendance,TimeManagement,Scheduling,Leave feature;
    class ActivityMonitoring,ComputerMonitoring,LocationTracking,FieldOperations feature;
    class Reviews,Goals,Coaching,Recognition,Insights feature;
```

## Information Architecture

### View link
 -  [Visual Sitemap (Octopus.do)](https://octopus.do/o4k4me2eb2q)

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

## Usecase Highlevel

![Usecase-highlevel-v2](./images/Usecase-highlevel-v3.png)

## Use Case Diagrams

### Core HR

![Core HR](./images/use-cases/core-hr-v3.png)

### Workforce Tracking

![Workforce Tracking](./images/use-cases/workforce-v3.png)

### Recruitment

![Recruitment](./images/use-cases/recruitment-v3.png)

### Time & Attendance

![Time & Attendance](./images/use-cases/time-attendance-v3.png)

### Payroll & Benefits

![Payroll & Benefits](./images/use-cases/payroll-v3.png)

### Performance

![Performance](./images/use-cases/performance-v3.png)

### Compliance

![Compliance](./images/use-cases/compliance-v3.png)

### Projects

![Projects](./images/use-cases/project-v3.png)

### Reports & Analytics

![Reports & Analytics](./images/use-cases/reports-v3.png)

## Swimlane Diagrams

### Core HR

![Employee Lifecycle](./images/swim-lane/employee-lifecycle.png)

### Workforce Tracking

![Workforce](./images/swim-lane/workforce.png)

### Recruitment

![Recruitment Hiring](./images/swim-lane/recruitment-hiring.png)

### Time & Attendance

![Attendance Leave](./images/swim-lane/attendance-leave.png)

### Payroll & Benefits

![Payroll](./images/swim-lane/payroll.png)

### Performance

![Performance](./images/swim-lane/performance.png)

### Platform

![User Access](./images/swim-lane/user-access.png)

### Compliance

![Compliance](./images/swim-lane/compliance.png)

### Analytics

![Analyze Report](./images/swim-lane/analyze-report.png)

### Projects

![Project Management](./images/swim-lane/project-management.png)
