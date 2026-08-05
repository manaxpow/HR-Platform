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

## Actor Relationships

![Usecase-highlevel](./images/Usecase-highlevel.png)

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
1. ![Create Employee Profile](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Employee/01-create-employee-profile.png)
2. ![View Employee Profile](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Employee/02-view-employee-profile.png)
3. ![Update Employee Profile](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Employee/03-update-employee-profile.png)

4. ![Upload Document](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Documents/04-upload-document.png)
5. ![View Document](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Documents/05-view-document.png)

6. ![Create Department](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Organization/06-create-department.png)
7. ![Create Position](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Organization/07-create-position.png)
8. ![View Organization Chart](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Organization/08-view-organization-chart.png)

9. ![Publish Announcement](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Employee%20Experience/09-publish-announcement.png)
10. ![View Company Directory](./images/use-cases/hr-platform-80-use-case-diagrams/Core%20HR/Employee%20Experience/10-view-company-directory.png)

### Workforce Tracking
11. ![Start Activity Tracking](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Activity%20Monitoring/11-start-activity-tracking.png)
12. ![Review Productivity Summary](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Activity%20Monitoring/12-review-productivity-summary.png)

13. ![Track Application Usage](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Computer%20Monitoring/13-track-application-usage.png)
14. ![Review Computer Activity](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Computer%20Monitoring/14-review-computer-activity.png)

15. ![Start Location Tracking](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Location%20Tracking/15-start-location-tracking.png)
16. ![View Employee Location](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Location%20Tracking/16-view-employee-location.png)

17. ![Assign Field Job](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Field%20Operations/17-assign-field-job.png)
18. ![Submit Field Report](./images/use-cases/hr-platform-80-use-case-diagrams/Workforce%20Tracking/Field%20Operations/18-submit-field-report.png)

### Recruitment
19. ![Create Job Requisition](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Hiring/19-create-job-requisition.png)
20. ![Publish Job Opening](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Hiring/20-publish-job-opening.png)
21. ![Screen Candidate](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Hiring/21-screen-candidate.png)
22. ![Create Job Offer](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Hiring/22-create-job-offer.png)

23. ![Send Candidate Email](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Communication/23-send-candidate-email.png)
24. ![Record Candidate Communication](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Communication/24-record-candidate-communication.png)

25. ![Create Onboarding Plan](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Onboarding/25-create-onboarding-plan.png)
26. ![Complete Onboarding](./images/use-cases/hr-platform-80-use-case-diagrams/Recruitment/Onboarding/26-complete-onboarding.png)

### Time & Attendance
27. ![Check In](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Attendance/27-check-in.png)
28. ![Check Out](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Attendance/28-check-out.png)
29. ![View Attendance Record](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Attendance/29-view-attendance-record.png)

30. ![Create Timesheet](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Time%20Management/30-create-timesheet.png)
31. ![Approve Timesheet](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Time%20Management/31-approve-timesheet.png)

32. ![Create Work Schedule](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Scheduling/32-create-work-schedule.png)
33. ![Assign Shift](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Scheduling/33-assign-shift.png)

34. ![Request Leave](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Leave/34-request-leave.png)
35. ![Approve Leave Request](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Leave/35-approve-leave-request.png)
36. ![View Leave Balance](./images/use-cases/hr-platform-80-use-case-diagrams/Time%20&%20Attendance/Leave/36-view-leave-balance.png)

### Payroll & Benefits
37. ![Calculate Payroll](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Payroll/37-calculate-payroll.png)
38. ![Approve Payroll](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Payroll/38-approve-payroll.png)
39. ![Generate Payslip](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Payroll/39-generate-payslip.png)

40. ![Create Benefit Plan](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Benefits/40-create-benefit-plan.png)
41. ![Enroll in Benefit](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Benefits/41-enroll-in-benefit.png)

42. ![Define Salary Structure](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Compensation/42-define-salary-structure.png)
43. ![Create Compensation Plan](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Compensation/43-create-compensation-plan.png)
44. ![Approve Salary Adjustment](./images/use-cases/hr-platform-80-use-case-diagrams/Payroll%20&%20Benefits/Compensation/44-approve-salary-adjustment.png)

### Performance
45. ![Create Review Cycle](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Reviews/45-create-review-cycle.png)
46. ![Complete Self Review](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Reviews/46-complete-self-review.png)
47. ![Complete Manager Review](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Reviews/47-complete-manager-review.png)

48. ![Create Goal](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Goals/48-create-goal.png)
49. ![Update Goal Progress](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Goals/49-update-goal-progress.png)
50. ![Review Goal](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Goals/50-review-goal.png)

51. ![Schedule One-on-One Meeting](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Coaching/51-schedule-one-on-one-meeting.png)
52. ![Create Development Plan](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Coaching/52-create-development-plan.png)

53. ![Send Employee Recognition](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Recognition/53-send-employee-recognition.png)

54. ![View Performance Dashboard](./images/use-cases/hr-platform-80-use-case-diagrams/Performance/Insights/54-view-performance-dashboard.png)

### Platform
55. ![Connect External System](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Integration/55-connect-external-system.png)
56. ![Configure API Integration](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Integration/56-configure-api-integration.png)

57. ![Log In](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Authentication/57-log-in.png)
58. ![Log Out](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Authentication/58-log-out.png)
59. ![Manage User Roles](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Authentication/59-manage-user-roles.png)

60. ![Access Mobile Application](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Mobile/60-access-mobile-application.png)
61. ![Receive Push Notification](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Mobile/61-receive-push-notification.png)

62. ![Send Notification](./images/use-cases/hr-platform-80-use-case-diagrams/Platform/Notifications/62-send-notification.png)

### Compliance
63. ![Define Compliance Policy](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Compliance%20Management/63-define-compliance-policy.png)
64. ![Track Compliance Status](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Compliance%20Management/64-track-compliance-status.png)

65. ![Define Governance Rule](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Governance/65-define-governance-rule.png)
66. ![Manage Approval Workflow](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Governance/66-manage-approval-workflow.png)

67. ![Manage Access Permission](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Security/67-manage-access-permission.png)
68. ![Monitor Security Event](./images/use-cases/hr-platform-80-use-case-diagrams/Compliance/Security/68-monitor-security-event.png)

### Analytics
69. ![Create Report](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Reporting/69-create-report.png)
70. ![Export Report](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Reporting/70-export-report.png)

71. ![View Dashboard](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Dashboards/71-view-dashboard.png)
72. ![Create Dashboard](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Dashboards/72-create-dashboard.png)

73. ![Analyze Workforce Data](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Data%20Analytics/73-analyze-workforce-data.png)
74. ![Analyze Performance Data](./images/use-cases/hr-platform-80-use-case-diagrams/Analytics/Data%20Analytics/74-analyze-performance-data.png)

### Projects
75. ![Create Project](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Project%20Management/75-create-project.png)
76. ![Assign Project Member](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Project%20Management/76-assign-project-member.png)
77. ![Track Project Progress](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Project%20Management/77-track-project-progress.png)

78. ![View Resource Availability](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Resource%20Management/78-view-resource-availability.png)
79. ![Allocate Resource](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Resource%20Management/79-allocate-resource.png)

80. ![Track Project Cost](./images/use-cases/hr-platform-80-use-case-diagrams/Projects/Financial%20Control/80-track-project-cost.png)
