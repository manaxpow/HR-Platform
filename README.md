# HR Platform Feature Map

[Figma Design](https://www.figma.com/design/zdmEvaHXfHBNyfO5F5zDxh/HR-Platform?node-id=0-1&p=f&t=5rI3iaCBTB84RRuS-0)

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

    %% =====================================================
    %% DASHBOARD
    %% =====================================================
    HR --> Dashboard["Dashboard"]


    %% =====================================================
    %% PEOPLE
    %% =====================================================
    HR --> People["People"]

    %% Employee Management - MAIN PAGE
    People --> EmployeeManagement["Employee Management"]

    EmployeeManagement --> EmployeeList["Employee List"]
    EmployeeManagement --> AddEmployee["Add Employee"]
    EmployeeManagement --> EmployeeDetail["Employee Detail"]

    %% Employee Detail - INFORMATION
    EmployeeDetail --> PersonalInformation["Personal Information"]
    EmployeeDetail --> EmploymentInformation["Employment Information"]
    EmployeeDetail --> EmployeeDocuments["Documents"]
    EmployeeDetail --> EmployeeHistory["Employment History"]
    EmployeeDetail --> UpdateEmployee["Update Employee"]


    %% Organization Management - MAIN PAGE
    People --> OrganizationManagement["Organization Management"]

    OrganizationManagement --> OrganizationChart["Organization Chart"]
    OrganizationManagement --> DepartmentManagement["Department Management"]
    OrganizationManagement --> PositionManagement["Position Management"]

    %% Department - INFORMATION
    DepartmentManagement --> DepartmentList["Department List"]
    DepartmentManagement --> DepartmentDetail["Department Detail"]
    DepartmentManagement --> AddDepartment["Add Department"]

    %% Position - INFORMATION
    PositionManagement --> PositionList["Position List"]
    PositionManagement --> PositionDetail["Position Detail"]
    PositionManagement --> AddPosition["Add Position"]


    %% Employee Lifecycle - MAIN PAGE
    People --> EmployeeLifecycle["Employee Lifecycle Management"]

    EmployeeLifecycle --> EmployeeChanges["Employee Changes"]
    EmployeeLifecycle --> TransferEmployee["Transfer Employee"]
    EmployeeLifecycle --> PromoteEmployee["Promote Employee"]
    EmployeeLifecycle --> ChangePosition["Change Position"]
    EmployeeLifecycle --> TerminateEmployee["Terminate Employee"]


    %% Document Management - MAIN PAGE
    People --> DocumentManagement["Document Management"]

    DocumentManagement --> EmployeeDocumentManagement["Employee Documents"]
    DocumentManagement --> CompanyPolicies["Company Policies"]
    DocumentManagement --> DocumentSearch["Search / Filter"]


    %% =====================================================
    %% RECRUITMENT
    %% =====================================================
    HR --> Recruitment["Recruitment"]

    Recruitment --> RecruitmentManagement["Recruitment Management"]
    Recruitment --> Integration["Integration"]
    Recruitment --> TemplateManagement["Template Management"]


    %% Recruitment Management
    RecruitmentManagement --> JobManagement["Job Management"]
    RecruitmentManagement --> ApplicationManagement["Application Management"]
    RecruitmentManagement --> RequirementManagement["Requirement Management"]
    RecruitmentManagement --> OfferManagement["Offer Management"]
    RecruitmentManagement --> OnboardingManagement["Onboarding Management"]
    RecruitmentManagement --> ScheduleManagement["Schedule Management"]
    RecruitmentManagement --> ProcessInterview["Process Interview"]


    %% Job
    JobManagement --> JobList["Job List"]
    JobManagement --> GenerateRecruitmentContentAI["AI Generate Recruitment Content"]
    JobManagement --> PublicJobAI["Public Job With AI"]


    %% Application
    ApplicationManagement --> ApplicationList["Application List"]
    ApplicationManagement --> AutoFilterAI["Auto Filter With AI"]
    ApplicationManagement --> TransformCVApplication["Transform CV to Application"]


    %% Requirement
    RequirementManagement --> RequirementList["Requirement List"]
    RequirementManagement --> AddRequirement["Add Requirement"]


    %% Offer
    OfferManagement --> OfferList["Offer List"]
    OfferManagement --> SendOffer["Send Offer"]


    %% Onboarding
    OnboardingManagement --> OnboardingList["Onboarding List"]
    OnboardingManagement --> SendOnboarding["Send Onboarding"]


    %% Schedule
    ScheduleManagement --> ScheduleList["Schedule List"]
    ScheduleManagement --> AddSchedule["Add Schedule"]


    %% Integration
    Integration --> IntegrationDetail["Integration Detail"]
    IntegrationDetail --> ConfigIntegration["Config Integration"]


    %% Template
    TemplateManagement --> TemplateList["Template List"]
    TemplateManagement --> AddTemplate["Add Template"]


    %% =====================================================
    %% TIME & ATTENDANCE
    %% =====================================================
    HR --> TimeAttendance["Time & Attendance"]

    TimeAttendance --> AttendanceManagement["Attendance Management"]
    AttendanceManagement --> AttendanceList["Attendance List"]
    AttendanceManagement --> AttendanceDetail["Attendance Detail"]

    TimeAttendance --> LeaveManagement["Leave Management"]
    LeaveManagement --> LeaveList["Leave Request List"]
    LeaveManagement --> LeaveDetail["Leave Request Detail"]

    TimeAttendance --> ShiftManagement["Shift Management"]
    ShiftManagement --> ShiftList["Shift List"]

    TimeAttendance --> Clock["Clock In / Clock Out"]


    %% =====================================================
    %% TRACKING
    %% =====================================================
    HR --> Tracking["Tracking"]

    %% Main Page
    Tracking --> TrackingManagement["Tracking Management"]

    %% Information inside Tracking Management
    TrackingManagement --> TrackingStatistics["Tracking Statistics"]
    TrackingManagement --> TrackingFilter["Search / Filter"]
    TrackingManagement --> EmployeeTrackingList["Employee Tracking List"]

    %% Select Employee
    EmployeeTrackingList --> EmployeeTrackingDetail["Employee Tracking Detail"]

    %% Employee Tracking Detail Sections
    EmployeeTrackingDetail --> TrackingOverview["Overview"]
    EmployeeTrackingDetail --> TimeTimesheet["Time & Timesheet"]
    EmployeeTrackingDetail --> EmployeeActivity["Activity"]
    EmployeeTrackingDetail --> EmployeeScreenshots["Screenshots"]
    EmployeeTrackingDetail --> EmployeeProductivity["Productivity"]
    EmployeeTrackingDetail --> EmployeeLocation["Location / GPS"]




    %% =====================================================
    %% PROJECTS
    %% =====================================================
    HR --> Projects["Projects"]

    Projects --> ProjectManagement["Project Management"]
    ProjectManagement --> ProjectList["Project List"]
    ProjectManagement --> ProjectDetail["Project Detail"]

    Projects --> TaskManagement["Task Management"]
    TaskManagement --> TaskBoard["Task Board"]
    TaskManagement --> TaskDetail["Task Detail"]

    Projects --> MyTasks["My Tasks"]

    Projects --> TimesheetApproval["Timesheet Approval"]
    TimesheetApproval --> ProjectTimesheetDetail["Timesheet Detail"]

    Projects --> ProjectReports["Project Reports"]


    %% =====================================================
    %% PERFORMANCE
    %% =====================================================
    HR --> Performance["Performance"]

    Performance --> PerformanceManagement["Performance Management"]

    Performance --> GoalManagement["Goal Management"]
    GoalManagement --> GoalList["Goal List"]
    GoalManagement --> GoalDetail["Goal Detail"]

    Performance --> ReviewManagement["Review Management"]
    ReviewManagement --> ReviewList["Review List"]
    ReviewManagement --> ReviewDetail["Review Detail"]

    Performance --> Feedback["Feedback"]

    Performance --> OneOnOne["1-on-1 Meetings"]
    OneOnOne --> OneOnOneList["Meeting List"]
    OneOnOne --> OneOnOneDetail["Meeting Detail"]

    Performance --> PerformanceInsights["Performance Insights"]


    %% =====================================================
    %% PAYROLL
    %% =====================================================
    HR --> Payroll["Payroll"]

    Payroll --> PayrollManagement["Payroll Management"]

    Payroll --> PayrollRun["Payroll Run"]
    PayrollRun --> PayrollDetail["Payroll Detail"]

    Payroll --> PayslipManagement["Payslip Management"]
    PayslipManagement --> PayslipList["Payslip List"]
    PayslipManagement --> PayslipDetail["Payslip Detail"]

    Payroll --> BenefitManagement["Benefit Management"]
    Payroll --> PayrollReports["Payroll Reports"]


    %% =====================================================
    %% REPORTS & ANALYTICS
    %% =====================================================
    HR --> Reports["Reports & Analytics"]

    Reports --> AnalyticsDashboard["Analytics Dashboard"]
    Reports --> ReportsCenter["Reports Center"]

    ReportsCenter --> RecruitmentReports["Recruitment Reports"]
    ReportsCenter --> AttendanceReports["Attendance Reports"]
    ReportsCenter --> TrackingReports["Tracking Reports"]
    ReportsCenter --> ProjectAnalytics["Project Reports"]
    ReportsCenter --> PerformanceReports["Performance Reports"]
    ReportsCenter --> PayrollAnalytics["Payroll Reports"]


    %% =====================================================
    %% ADMINISTRATION
    %% =====================================================
    HR --> Administration["Administration"]

    Administration --> UserManagement["User Management"]
    Administration --> RolesPermissions["Roles & Permissions"]
    Administration --> CompanySettings["Company Settings"]
    Administration --> SystemSettings["System Settings"]


    %% =====================================================
    %% MY ACCOUNT
    %% =====================================================
    HR --> Account["My Account"]

    Account --> MyProfile["My Profile"]
    Account --> Security["Security"]
    Account --> NotificationSettings["Notification Settings"]


    %% =====================================================
    %% STYLES
    %% =====================================================

    %% ROOT
    classDef root fill:#1E3A8A,color:#FFFFFF,stroke:#172554,stroke-width:3px,font-weight:bold;

    %% MODULE
    classDef module fill:#DBEAFE,color:#1E3A8A,stroke:#2563EB,stroke-width:2px,font-weight:bold;

    %% PINK = MAIN PAGE
    classDef mainPage fill:#FCE7F3,color:#831843,stroke:#EC4899,stroke-width:2px,font-weight:bold;

    %% YELLOW = SUB PAGE
    classDef subPage fill:#FEF3C7,color:#78350F,stroke:#D97706,stroke-width:1.5px,font-weight:bold;

    %% WHITE = INFORMATION / DETAIL / SECTION
    classDef info fill:#FFFFFF,color:#1F2937,stroke:#94A3B8,stroke-width:1px;

    %% ACTION / POPUP
    classDef action fill:#FFF7D6,color:#78350F,stroke:#F59E0B,stroke-width:1px,stroke-dasharray:5 3;


    %% =====================================================
    %% ROOT
    %% =====================================================
    class HR root;


    %% =====================================================
    %% MODULES
    %% =====================================================
    class Dashboard,People,Recruitment,TimeAttendance,Tracking,Projects,Performance,Payroll,Reports,Administration,Account module;


    %% =====================================================
    %% MAIN PAGES - PINK
    %% =====================================================

    class EmployeeManagement,OrganizationManagement,EmployeeLifecycle,DocumentManagement mainPage;

    class RecruitmentManagement,Integration,TemplateManagement mainPage;

    class AttendanceManagement,LeaveManagement,ShiftManagement mainPage;

    class TrackingManagement mainPage;

    class ProjectManagement,TaskManagement mainPage;

    class PerformanceManagement,GoalManagement,ReviewManagement mainPage;

    class PayrollManagement,PayrollRun,PayslipManagement,BenefitManagement mainPage;

    class ReportsCenter,AnalyticsDashboard mainPage;

    class UserManagement,RolesPermissions,CompanySettings,SystemSettings mainPage;


    %% =====================================================
    %% SUB PAGES - YELLOW
    %% =====================================================

    class EmployeeDetail,DepartmentManagement,PositionManagement subPage;

    class JobManagement,ApplicationManagement,RequirementManagement,OfferManagement,OnboardingManagement,ScheduleManagement,ProcessInterview subPage;

    class IntegrationDetail subPage;

    class Clock subPage;

    class EmployeeTrackingDetail subPage;

    class TaskBoard,MyTasks,TimesheetApproval,ProjectReports subPage;

    class Feedback,OneOnOne,PerformanceInsights subPage;

    class PayrollReports subPage;

    class RecruitmentReports,AttendanceReports,TrackingReports,ProjectAnalytics,PerformanceReports,PayrollAnalytics subPage;

    class MyProfile,Security,NotificationSettings subPage;


    %% =====================================================
    %% INFORMATION / DETAIL / SECTION - WHITE
    %% =====================================================

    %% Employee
    class EmployeeList,PersonalInformation,EmploymentInformation,EmployeeDocuments,EmployeeHistory info;

    %% Organization
    class OrganizationChart,DepartmentList,DepartmentDetail,PositionList,PositionDetail info;

    %% Employee Lifecycle
    class EmployeeChanges,TransferEmployee,PromoteEmployee,ChangePosition,TerminateEmployee info;

    %% Documents
    class EmployeeDocumentManagement,CompanyPolicies,DocumentSearch info;

    %% Recruitment
    class JobList,ApplicationList,RequirementList,OfferList,OnboardingList,ScheduleList,TemplateList info;

    %% Attendance
    class AttendanceList,AttendanceDetail,LeaveList,LeaveDetail,ShiftList info;

    %% Tracking Management
    class TrackingStatistics,TrackingFilter,EmployeeTrackingList info;

    %% Employee Tracking Detail
    class TrackingOverview,TimeTimesheet,EmployeeActivity,EmployeeScreenshots,EmployeeProductivity,EmployeeLocation info;



    %% Projects
    class ProjectList,ProjectDetail,TaskDetail,ProjectTimesheetDetail info;

    %% Performance
    class GoalList,GoalDetail,ReviewList,ReviewDetail,OneOnOneList,OneOnOneDetail info;

    %% Payroll
    class PayrollDetail,PayslipList,PayslipDetail info;


    %% =====================================================
    %% ACTION / POPUP / FLOW
    %% =====================================================

    class AddEmployee,UpdateEmployee,AddDepartment,AddPosition action;

    class GenerateRecruitmentContentAI,PublicJobAI,AutoFilterAI,TransformCVApplication action;

    class AddRequirement,SendOffer,SendOnboarding,AddSchedule action;

    class ConfigIntegration,AddTemplate action;
```

### Pages / Screens Summary

| Color | Description | Count |
| :--- | :--- | :---: |
| 🩷 **Main Page** | Main Screen / Management Screen | 26 |
| 🟨 **Sub Page** | Sub Screen | 30 |
| **Total Screens** | (Main + Sub) | **56** |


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
