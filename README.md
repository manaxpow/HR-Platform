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

```mermaid
flowchart LR

    HR["HR Platform"]

    %% =========================
    %% LEVEL 1
    %% =========================
    HR --> DASHBOARD["Dashboard"]
    HR --> PEOPLE["People"]
    HR --> RECRUITMENT["Recruitment"]
    HR --> TIME["Time"]
    HR --> PROJECTS["Projects"]
    HR --> TRACKING["Tracking"]
    HR --> PERFORMANCE["Performance"]
    HR --> PAYROLL["Payroll"]
    HR --> REPORTS["Reports"]
    HR --> ADMIN["Administration"]
    HR --> ACCOUNT["My Account"]

    %% =========================
    %% DASHBOARD
    %% =========================
    DASHBOARD --> MY_DASHBOARD["My Dashboard"]
    DASHBOARD --> TEAM_DASHBOARD["Team Dashboard"]
    DASHBOARD --> EXECUTIVE_DASHBOARD["Executive Dashboard"]
    DASHBOARD --> DASH_NOTIFICATIONS["Notifications"]

    %% =========================
    %% PEOPLE
    %% =========================
    PEOPLE --> EMPLOYEES["Employees"]
    PEOPLE --> ORGANIZATION["Organization"]
    PEOPLE --> EXPERIENCE["Employee Experience"]

    EMPLOYEES --> DIRECTORY["Directory"]
    EMPLOYEES --> EMPLOYEE_PROFILE["Employee Profile"]
    EMPLOYEES --> EMPLOYMENT["Employment"]
    EMPLOYEES --> EMP_DOCUMENTS["Documents"]
    EMPLOYEES --> EMP_COMPENSATION["Compensation"]
    EMPLOYEES --> EMP_PERFORMANCE["Performance"]
    EMPLOYEES --> EMP_ATTENDANCE["Attendance"]
    EMPLOYEES --> EMP_ACTIVITY["Activity"]

    ORGANIZATION --> DEPARTMENTS["Departments"]
    ORGANIZATION --> TEAMS["Teams"]
    ORGANIZATION --> POSITIONS["Positions"]
    ORGANIZATION --> LOCATIONS["Locations"]

    EXPERIENCE --> ANNOUNCEMENTS["Announcements"]
    EXPERIENCE --> RECOGNITION["Recognition"]
    EXPERIENCE --> SURVEYS["Surveys"]

    %% =========================
    %% RECRUITMENT
    %% =========================
    RECRUITMENT --> JOBS["Jobs"]
    RECRUITMENT --> CANDIDATES["Candidates"]
    RECRUITMENT --> INTERVIEWS["Interviews"]
    RECRUITMENT --> OFFERS["Offers"]
    RECRUITMENT --> ONBOARDING["Onboarding"]

    %% =========================
    %% TIME
    %% =========================
    TIME --> ATTENDANCE["Attendance"]
    TIME --> TIMESHEETS["Timesheets"]
    TIME --> LEAVE["Leave"]
    TIME --> SCHEDULING["Scheduling"]
    TIME --> OVERTIME["Overtime"]

    %% =========================
    %% PROJECTS
    %% =========================
    PROJECTS --> PROJECT_LIST["Projects"]
    PROJECTS --> TASKS["Tasks"]
    PROJECTS --> RESOURCES["Resources"]
    PROJECTS --> BUDGETS["Budgets"]
    PROJECTS --> BILLABLE_HOURS["Billable Hours"]

    %% =========================
    %% TRACKING
    %% =========================
    TRACKING --> LIVE_ACTIVITY["Live Activity"]
    TRACKING --> SCREENSHOTS["Screenshots"]
    TRACKING --> APP_USAGE["App Usage"]
    TRACKING --> GPS_TRACKING["GPS Tracking"]
    TRACKING --> FIELD_OPERATIONS["Field Operations"]
    TRACKING --> PRODUCTIVITY_REPORTS["Productivity Reports"]

    %% =========================
    %% PERFORMANCE
    %% =========================
    PERFORMANCE --> REVIEWS["Reviews"]
    PERFORMANCE --> GOALS["Goals"]
    PERFORMANCE --> ONE_ON_ONE["1-on-1 Meetings"]
    PERFORMANCE --> FEEDBACK["Feedback"]
    PERFORMANCE --> TALENT_MATRIX["Talent Matrix"]

    %% =========================
    %% PAYROLL
    %% =========================
    PAYROLL --> PAYROLL_MAIN["Payroll"]
    PAYROLL --> PAYSLIPS["Payslips"]
    PAYROLL --> BENEFITS["Benefits"]
    PAYROLL --> PAY_COMPENSATION["Compensation"]
    PAYROLL --> BONUSES["Bonuses"]

    %% =========================
    %% REPORTS
    %% =========================
    REPORTS --> WORKFORCE_REPORTS["Workforce"]
    REPORTS --> ATTENDANCE_REPORTS["Attendance"]
    REPORTS --> PERFORMANCE_REPORTS["Performance"]
    REPORTS --> PAYROLL_REPORTS["Payroll"]
    REPORTS --> PROJECT_REPORTS["Projects"]
    REPORTS --> CUSTOM_REPORTS["Custom Reports"]

    %% =========================
    %% ADMINISTRATION
    %% =========================
    ADMIN --> COMPANY["Company"]
    ADMIN --> ROLES["Roles & Permissions"]
    ADMIN --> WORKFLOWS["Workflows"]
    ADMIN --> COMPLIANCE["Compliance"]
    ADMIN --> INTEGRATIONS["Integrations"]
    ADMIN --> ADMIN_NOTIFICATIONS["Notifications"]
    ADMIN --> API["API"]
    ADMIN --> AUDIT_LOGS["Audit Logs"]

    %% =========================
    %% MY ACCOUNT
    %% =========================
    ACCOUNT --> PROFILE["Profile"]
    ACCOUNT --> PREFERENCES["Preferences"]
    ACCOUNT --> SECURITY["Security"]
    ACCOUNT --> CONNECTED_APPS["Connected Apps"]

    %% =========================
    %% STYLES
    %% =========================
    classDef root fill:#1E3A8A,color:#FFFFFF,stroke:#172554,stroke-width:3px,font-weight:bold;

    classDef main fill:#DBEAFE,color:#1E3A8A,stroke:#2563EB,stroke-width:2px,font-weight:bold;

    classDef group fill:#FEF3C7,color:#78350F,stroke:#D97706,stroke-width:1.5px,font-weight:bold;

    classDef item fill:#FFFFFF,color:#1F2937,stroke:#94A3B8,stroke-width:1px;

    class HR root;

    class DASHBOARD,PEOPLE,RECRUITMENT,TIME,PROJECTS,TRACKING,PERFORMANCE,PAYROLL,REPORTS,ADMIN,ACCOUNT main;

    class EMPLOYEES,ORGANIZATION,EXPERIENCE group;

    class MY_DASHBOARD,TEAM_DASHBOARD,EXECUTIVE_DASHBOARD,DASH_NOTIFICATIONS item;

    class DIRECTORY,EMPLOYEE_PROFILE,EMPLOYMENT,EMP_DOCUMENTS,EMP_COMPENSATION,EMP_PERFORMANCE,EMP_ATTENDANCE,EMP_ACTIVITY item;

    class DEPARTMENTS,TEAMS,POSITIONS,LOCATIONS item;

    class ANNOUNCEMENTS,RECOGNITION,SURVEYS item;

    class JOBS,CANDIDATES,INTERVIEWS,OFFERS,ONBOARDING item;

    class ATTENDANCE,TIMESHEETS,LEAVE,SCHEDULING,OVERTIME item;

    class PROJECT_LIST,TASKS,RESOURCES,BUDGETS,BILLABLE_HOURS item;

    class LIVE_ACTIVITY,SCREENSHOTS,APP_USAGE,GPS_TRACKING,FIELD_OPERATIONS,PRODUCTIVITY_REPORTS item;

    class REVIEWS,GOALS,ONE_ON_ONE,FEEDBACK,TALENT_MATRIX item;

    class PAYROLL_MAIN,PAYSLIPS,BENEFITS,PAY_COMPENSATION,BONUSES item;

    class WORKFORCE_REPORTS,ATTENDANCE_REPORTS,PERFORMANCE_REPORTS,PAYROLL_REPORTS,PROJECT_REPORTS,CUSTOM_REPORTS item;

    class COMPANY,ROLES,WORKFLOWS,COMPLIANCE,INTEGRATIONS,ADMIN_NOTIFICATIONS,API,AUDIT_LOGS item;

    class PROFILE,PREFERENCES,SECURITY,CONNECTED_APPS item;
```

## Usecase Highlevel

![Usecase-highlevel-v2](./images/Usecase-highlevel-v2.png)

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

## Use Case Diagrams

### Core HR

![Core HR](./images/use-cases/core-hr.png?v=2)

### Workforce Tracking

![Workforce Tracking](./images/use-cases/workforce.png?v=2)

### Recruitment

![Recruitment](./images/use-cases/recruitment.png?v=2)

### Time & Attendance

![Time & Attendance](./images/use-cases/time-attendance.png?v=2)

### Payroll & Benefits

![Payroll & Benefits](./images/use-cases/benefit.png?v=2)

### Performance

![Performance](./images/use-cases/performance.png?v=2)

### Compliance

![Compliance](./images/use-cases/compliance.png?v=2)

### Projects

![Projects](./images/use-cases/project.png?v=2)

### Reports & Analytics

![Reports & Analytics](./images/use-cases/reports.png?v=2)
