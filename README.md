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

## Actor Relationships

```mermaid
flowchart LR

    %% =========================
    %% LEFT ACTORS
    %% =========================
    subgraph LEFT[" "]
        direction TB
        Admin["System Administrator"]
        HR["HR Manager"]
        Recruiter["Recruiter"]
    end

    %% =========================
    %% HR PLATFORM
    %% =========================
    subgraph HRPlatform["HR Platform"]
        direction TB

        Platform["Platform"]
        Compliance["Compliance"]
        Analytics["Analytics"]
        Core["Core HR"]
        Recruitment["Recruitment"]
        Time["Time & Attendance"]
        Performance["Performance"]
        Tracking["Workforce Tracking"]
        Projects["Projects"]
        PayrollBenefits["Payroll & Benefits"]
    end

    %% =========================
    %% RIGHT ACTORS
    %% =========================
    subgraph RIGHT[" "]
        direction TB
        Employee["Employee"]
        ProjectManager["Project Manager"]
        PayrollOfficer["Payroll Officer"]
    end

    %% =========================
    %% FORCE LEFT → CENTER → RIGHT
    %% =========================
    LEFT ~~~ HRPlatform
    HRPlatform ~~~ RIGHT

    %% =========================
    %% ACTOR RELATIONSHIPS
    %% =========================

    Admin --- Platform
    Admin --- Compliance
    Admin --- Analytics

    HR --- Core
    HR --- Recruitment
    HR --- Time
    HR --- Performance

    Recruiter --- Recruitment

    Core --- Employee
    Time --- Employee
    Performance --- Employee
    Tracking --- Employee
    PayrollBenefits --- Employee

    Projects --- ProjectManager
    Tracking --- ProjectManager
    Performance --- ProjectManager
    Analytics --- ProjectManager

    PayrollBenefits --- PayrollOfficer
    Analytics --- PayrollOfficer

    %% =========================
    %% STYLES
    %% =========================
    style LEFT fill:none,stroke:none
    style RIGHT fill:none,stroke:none

    classDef actor fill:#ffffff,stroke:#2563eb,stroke-width:2px,color:#111,font-weight:bold;
    classDef module fill:#dbeafe,stroke:#2563eb,stroke-width:1.5px,color:#111;

    class Admin,HR,Recruiter,Employee,ProjectManager,PayrollOfficer actor;
    class Platform,Compliance,Analytics,Core,Recruitment,Time,Performance,Tracking,Projects,PayrollBenefits module;
```

## Feature Use Cases

### Core HR

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#fca5a5,stroke:#ef4444,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    CORE_HR["Core HR<br/>21 Use Cases"]

    CORE_HR --> Employee["Employee<br/>6 Use Cases"]
    CORE_HR --> Documents["Documents<br/>5 Use Cases"]
    CORE_HR --> Organization["Organization<br/>5 Use Cases"]
    CORE_HR --> EmployeeExperience["Employee Experience<br/>5 Use Cases"]

    Employee --> E1["Create Employee Profile"]
    Employee --> E2["View Employee Profile"]
    Employee --> E3["Update Employee Profile"]
    Employee --> E4["Transfer Employee"]
    Employee --> E5["Deactivate Employee"]
    Employee --> E6["View Employment History"]

    Documents --> DOC1["Upload Document"]
    Documents --> DOC2["View Document"]
    Documents --> DOC3["Update Document"]
    Documents --> DOC4["Request Electronic Signature"]
    Documents --> DOC5["Archive Document"]

    Organization --> O1["Create Department"]
    Organization --> O2["Create Position"]
    Organization --> O3["Assign Reporting Manager"]
    Organization --> O4["View Organization Chart"]
    Organization --> O5["Update Organization Structure"]

    EmployeeExperience --> EE1["Publish Announcement"]
    EmployeeExperience --> EE2["Submit Employee Feedback"]
    EmployeeExperience --> EE3["Conduct Employee Survey"]
    EmployeeExperience --> EE4["View Company Directory"]
    EmployeeExperience --> EE5["Recognize Colleague"]

    class CORE_HR module;
    class Employee,Documents,Organization,EmployeeExperience feature;
```

### Workforce Tracking

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#67e8f9,stroke:#0891b2,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    TRACKING["Workforce Tracking<br/>20 Use Cases"]

    TRACKING --> ActivityMonitoring["Activity Monitoring<br/>5 Use Cases"]
    TRACKING --> ComputerMonitoring["Computer Monitoring<br/>5 Use Cases"]
    TRACKING --> LocationTracking["Location Tracking<br/>5 Use Cases"]
    TRACKING --> FieldOperations["Field Operations<br/>5 Use Cases"]

    ActivityMonitoring --> AM1["Start Activity Tracking"]
    ActivityMonitoring --> AM2["Stop Activity Tracking"]
    ActivityMonitoring --> AM3["View Activity Timeline"]
    ActivityMonitoring --> AM4["Measure Activity Level"]
    ActivityMonitoring --> AM5["Review Productivity Summary"]

    ComputerMonitoring --> CM1["Capture Screenshot"]
    ComputerMonitoring --> CM2["Track Application Usage"]
    ComputerMonitoring --> CM3["Track Website Usage"]
    ComputerMonitoring --> CM4["Configure Monitoring Policy"]
    ComputerMonitoring --> CM5["Review Computer Activity"]

    LocationTracking --> LT1["Start Location Tracking"]
    LocationTracking --> LT2["View Employee Location"]
    LocationTracking --> LT3["Create Geofence"]
    LocationTracking --> LT4["Detect Geofence Entry"]
    LocationTracking --> LT5["View Location History"]

    FieldOperations --> FO1["Assign Field Job"]
    FieldOperations --> FO2["View Field Schedule"]
    FieldOperations --> FO3["Check In at Job Site"]
    FieldOperations --> FO4["Submit Field Report"]
    FieldOperations --> FO5["Verify Field Visit"]

    class TRACKING module;
    class ActivityMonitoring,ComputerMonitoring,LocationTracking,FieldOperations feature;
```

### Recruitment

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#fdba74,stroke:#f97316,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    RECRUITMENT["Recruitment<br/>16 Use Cases"]

    RECRUITMENT --> Hiring["Hiring<br/>7 Use Cases"]
    RECRUITMENT --> Communication["Communication<br/>4 Use Cases"]
    RECRUITMENT --> Onboarding["Onboarding<br/>5 Use Cases"]

    Hiring --> H1["Create Job Requisition"]
    Hiring --> H2["Approve Job Requisition"]
    Hiring --> H3["Publish Job Opening"]
    Hiring --> H4["Receive Application"]
    Hiring --> H5["Screen Candidate"]
    Hiring --> H6["Schedule Interview"]
    Hiring --> H7["Create Job Offer"]

    Communication --> C1["Send Candidate Email"]
    Communication --> C2["Configure Email Template"]
    Communication --> C3["Record Candidate Communication"]
    Communication --> C4["Send Interview Reminder"]

    Onboarding --> ON1["Create Onboarding Plan"]
    Onboarding --> ON2["Assign Onboarding Task"]
    Onboarding --> ON3["Submit New Hire Document"]
    Onboarding --> ON4["Track Onboarding Progress"]
    Onboarding --> ON5["Complete Onboarding"]

    class RECRUITMENT module;
    class Hiring,Communication,Onboarding feature;
```

### Time & Attendance

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#86efac,stroke:#16a34a,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    TIME_ATTENDANCE["Time & Attendance<br/>21 Use Cases"]

    TIME_ATTENDANCE --> Attendance["Attendance<br/>5 Use Cases"]
    TIME_ATTENDANCE --> TimeManagement["Time Management<br/>5 Use Cases"]
    TIME_ATTENDANCE --> Scheduling["Scheduling<br/>5 Use Cases"]
    TIME_ATTENDANCE --> Leave["Leave<br/>6 Use Cases"]

    Attendance --> AT1["Check In"]
    Attendance --> AT2["Check Out"]
    Attendance --> AT3["View Attendance Record"]
    Attendance --> AT4["Correct Attendance Record"]
    Attendance --> AT5["Approve Attendance Correction"]

    TimeManagement --> TM1["Create Timesheet"]
    TimeManagement --> TM2["Record Working Time"]
    TimeManagement --> TM3["Submit Timesheet"]
    TimeManagement --> TM4["Approve Timesheet"]
    TimeManagement --> TM5["View Overtime"]

    Scheduling --> SC1["Create Work Schedule"]
    Scheduling --> SC2["Assign Shift"]
    Scheduling --> SC3["Update Shift"]
    Scheduling --> SC4["Request Shift Change"]
    Scheduling --> SC5["Approve Shift Change"]

    Leave --> L1["Configure Leave Policy"]
    Leave --> L2["Request Leave"]
    Leave --> L3["Approve Leave Request"]
    Leave --> L4["Reject Leave Request"]
    Leave --> L5["Cancel Leave Request"]
    Leave --> L6["View Leave Balance"]

    class TIME_ATTENDANCE module;
    class Attendance,TimeManagement,Scheduling,Leave feature;
```

### Payroll & Benefits

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#f87171,stroke:#dc2626,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    PAYROLL_BENEFITS["Payroll & Benefits<br/>16 Use Cases"]

    PAYROLL_BENEFITS --> Payroll["Payroll<br/>6 Use Cases"]
    PAYROLL_BENEFITS --> Benefits["Benefits<br/>5 Use Cases"]
    PAYROLL_BENEFITS --> Compensation["Compensation<br/>5 Use Cases"]

    Payroll --> P1["Configure Payroll Cycle"]
    Payroll --> P2["Calculate Payroll"]
    Payroll --> P3["Review Payroll"]
    Payroll --> P4["Approve Payroll"]
    Payroll --> P5["Generate Payslip"]
    Payroll --> P6["Process Payroll Payment"]

    Benefits --> B1["Create Benefit Plan"]
    Benefits --> B2["Assign Employee Benefit"]
    Benefits --> B3["Enroll in Benefit"]
    Benefits --> B4["Update Benefit Enrollment"]
    Benefits --> B5["View Benefit Summary"]

    Compensation --> CP1["Define Salary Structure"]
    Compensation --> CP2["Manage Salary Band"]
    Compensation --> CP3["Create Compensation Plan"]
    Compensation --> CP4["Approve Salary Adjustment"]
    Compensation --> CP5["View Compensation History"]

    class PAYROLL_BENEFITS module;
    class Payroll,Benefits,Compensation feature;
```

### Performance

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#7dd3fc,stroke:#0284c7,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    PERFORMANCE["Performance<br/>22 Use Cases"]

    PERFORMANCE --> Reviews["Reviews<br/>5 Use Cases"]
    PERFORMANCE --> Goals["Goals<br/>5 Use Cases"]
    PERFORMANCE --> Coaching["Coaching<br/>4 Use Cases"]
    PERFORMANCE --> Recognition["Recognition<br/>4 Use Cases"]
    PERFORMANCE --> Insights["Insights<br/>4 Use Cases"]

    Reviews --> RV1["Create Review Cycle"]
    Reviews --> RV2["Assign Performance Review"]
    Reviews --> RV3["Complete Self Review"]
    Reviews --> RV4["Complete Manager Review"]
    Reviews --> RV5["Finalize Performance Review"]

    Goals --> GO1["Create Goal"]
    Goals --> GO2["Assign Goal"]
    Goals --> GO3["Update Goal Progress"]
    Goals --> GO4["Review Goal"]
    Goals --> GO5["Close Goal"]

    Coaching --> CO1["Schedule One-on-One Meeting"]
    Coaching --> CO2["Record Coaching Note"]
    Coaching --> CO3["Create Development Plan"]
    Coaching --> CO4["Track Development Progress"]

    Recognition --> RE1["Send Employee Recognition"]
    Recognition --> RE2["Create Recognition Program"]
    Recognition --> RE3["Award Employee"]
    Recognition --> RE4["View Recognition History"]

    Insights --> IN1["View Performance Dashboard"]
    Insights --> IN2["Compare Employee Performance"]
    Insights --> IN3["Identify Performance Trend"]
    Insights --> IN4["Generate Performance Report"]

    class PERFORMANCE module;
    class Reviews,Goals,Coaching,Recognition,Insights feature;
```

### Platform

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#5eead4,stroke:#0f766e,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    PLATFORM["Platform<br/>17 Use Cases"]

    PLATFORM --> Integration["Integration<br/>4 Use Cases"]
    PLATFORM --> Authentication["Authentication<br/>5 Use Cases"]
    PLATFORM --> Mobile["Mobile<br/>4 Use Cases"]
    PLATFORM --> Notifications["Notifications<br/>4 Use Cases"]

    Integration --> I1["Connect External System"]
    Integration --> I2["Configure API Integration"]
    Integration --> I3["Import Data"]
    Integration --> I4["Export Data"]

    Authentication --> A1["Log In"]
    Authentication --> A2["Log Out"]
    Authentication --> A3["Reset Password"]
    Authentication --> A4["Manage User Roles"]
    Authentication --> A5["Configure Multi-Factor Authentication"]

    Mobile --> M1["Access Mobile Application"]
    Mobile --> M2["View Mobile Dashboard"]
    Mobile --> M3["Submit Mobile Request"]
    Mobile --> M4["Receive Push Notification"]

    Notifications --> N1["Create Notification"]
    Notifications --> N2["Configure Notification Template"]
    Notifications --> N3["Send Notification"]
    Notifications --> N4["Manage Notification Preferences"]

    class PLATFORM module;
    class Integration,Authentication,Mobile,Notifications feature;
```

### Compliance

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#a7f3d0,stroke:#15803d,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    COMPLIANCE["Compliance<br/>13 Use Cases"]

    COMPLIANCE --> ComplianceFeature["Compliance Management<br/>4 Use Cases"]
    COMPLIANCE --> Governance["Governance<br/>4 Use Cases"]
    COMPLIANCE --> Security["Security<br/>5 Use Cases"]

    ComplianceFeature --> C1["Define Compliance Policy"]
    ComplianceFeature --> C2["Assign Compliance Training"]
    ComplianceFeature --> C3["Track Compliance Status"]
    ComplianceFeature --> C4["Generate Compliance Report"]

    Governance --> G1["Define Governance Rule"]
    Governance --> G2["Manage Approval Workflow"]
    Governance --> G3["Maintain Audit Log"]
    Governance --> G4["Review Policy Violation"]

    Security --> S1["Manage Access Permission"]
    Security --> S2["Configure Security Policy"]
    Security --> S3["Monitor Security Event"]
    Security --> S4["Manage Data Privacy"]
    Security --> S5["Review Access History"]

    class COMPLIANCE module;
    class ComplianceFeature,Governance,Security feature;
```

### Analytics

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#fdba74,stroke:#ea580c,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    ANALYTICS["Analytics<br/>14 Use Cases"]

    ANALYTICS --> Reporting["Reporting<br/>5 Use Cases"]
    ANALYTICS --> Dashboards["Dashboards<br/>4 Use Cases"]
    ANALYTICS --> AnalyticsFeature["Data Analytics<br/>5 Use Cases"]

    Reporting --> R1["Create Report"]
    Reporting --> R2["Configure Report Filter"]
    Reporting --> R3["Schedule Report"]
    Reporting --> R4["Export Report"]
    Reporting --> R5["Share Report"]

    Dashboards --> D1["View Dashboard"]
    Dashboards --> D2["Create Dashboard"]
    Dashboards --> D3["Configure Dashboard Widget"]
    Dashboards --> D4["Set Dashboard Permission"]

    AnalyticsFeature --> AN1["Analyze Workforce Data"]
    AnalyticsFeature --> AN2["Analyze Attendance Data"]
    AnalyticsFeature --> AN3["Analyze Performance Data"]
    AnalyticsFeature --> AN4["Analyze Payroll Data"]
    AnalyticsFeature --> AN5["View Predictive Insight"]

    class ANALYTICS module;
    class Reporting,Dashboards,AnalyticsFeature feature;
```

### Projects

```mermaid
flowchart LR
    classDef default fill:#f8fafc,stroke:#cbd5e1,color:#111;
    classDef module fill:#d8b4fe,stroke:#9333ea,color:#111,font-weight:bold;
    classDef feature fill:#ffffff,stroke:#f59e0b,color:#111,font-weight:bold;

    PROJECTS["Projects<br/>16 Use Cases"]

    PROJECTS --> ProjectManagement["Project Management<br/>6 Use Cases"]
    PROJECTS --> ResourceManagement["Resource Management<br/>5 Use Cases"]
    PROJECTS --> FinancialControl["Financial Control<br/>5 Use Cases"]

    ProjectManagement --> PM1["Create Project"]
    ProjectManagement --> PM2["Update Project"]
    ProjectManagement --> PM3["Assign Project Member"]
    ProjectManagement --> PM4["Create Task"]
    ProjectManagement --> PM5["Track Project Progress"]
    ProjectManagement --> PM6["Close Project"]

    ResourceManagement --> RM1["View Resource Availability"]
    ResourceManagement --> RM2["Allocate Resource"]
    ResourceManagement --> RM3["Reassign Resource"]
    ResourceManagement --> RM4["Track Resource Workload"]
    ResourceManagement --> RM5["Release Resource"]

    FinancialControl --> FC1["Define Project Budget"]
    FinancialControl --> FC2["Record Project Expense"]
    FinancialControl --> FC3["Track Project Cost"]
    FinancialControl --> FC4["Approve Project Expense"]
    FinancialControl --> FC5["Generate Financial Report"]

    class PROJECTS module;
    class ProjectManagement,ResourceManagement,FinancialControl feature;
```
