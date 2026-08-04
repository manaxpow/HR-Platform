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

![Usecase-highlevel](./images/Usecase-highlevel.png)

## Use Case Diagrams

### Core HR
1. ![Announce](./images/use-case-diagrams/CoreHR/anounce.png)
2. ![Create Position](./images/use-case-diagrams/CoreHR/create-position.png)
3. ![Department Manage](./images/use-case-diagrams/CoreHR/department-manage.png)
4. ![Directory](./images/use-case-diagrams/CoreHR/directory.png)
5. ![Manage Profile](./images/use-case-diagrams/CoreHR/manage-profile.png)
6. ![Org Chart](./images/use-case-diagrams/CoreHR/org-chart.png)
7. ![Update Profile](./images/use-case-diagrams/CoreHR/update-profile.png)
8. ![Upload Doc](./images/use-case-diagrams/CoreHR/upload-doc.png)
9. ![View Document](./images/use-case-diagrams/CoreHR/view-document.png)
10. ![View Profile](./images/use-case-diagrams/CoreHR/view-profile.png)

### Workforce Tracking
11. ![Assign Job](./images/use-case-diagrams/Workforce/asign-job.png)
12. ![Review Activity](./images/use-case-diagrams/Workforce/review-activity.png)
13. ![Review Productivity](./images/use-case-diagrams/Workforce/review-productivity.png)
14. ![Start Tracking](./images/use-case-diagrams/Workforce/start-tracking.png)
15. ![Submit Report](./images/use-case-diagrams/Workforce/submit-report.png)
16. ![Track App](./images/use-case-diagrams/Workforce/track-app.png)
17. ![Track Location](./images/use-case-diagrams/Workforce/track-location.png)
18. ![View Location](./images/use-case-diagrams/Workforce/view-location.png)

### Recruitment
19. ![Complete Onboard](./images/use-case-diagrams/Recruitment/complete-onboard.png)
20. ![Create Job](./images/use-case-diagrams/Recruitment/create-job.png)
21. ![Create Offer](./images/use-case-diagrams/Recruitment/create-offer.png)
22. ![Create Onboarding Plan](./images/use-case-diagrams/Recruitment/create-onboarding-plan.png)
23. ![Publish Job](./images/use-case-diagrams/Recruitment/publish-job.png)
24. ![Record Communication](./images/use-case-diagrams/Recruitment/record-comunication.png)
25. ![Screen](./images/use-case-diagrams/Recruitment/screen.png)
26. ![Send Mail](./images/use-case-diagrams/Recruitment/send-mail.png)

### Time & Attendance
27. ![Approve Leave](./images/use-case-diagrams/Time%20&%20Attendance/approve-leave.png)
28. ![Approve Timesheet](./images/use-case-diagrams/Time%20&%20Attendance/approve-timesheet.png)
29. ![Check Attendance](./images/use-case-diagrams/Time%20&%20Attendance/check-attendance.png)
30. ![Check Out](./images/use-case-diagrams/Time%20&%20Attendance/check-out.png)
31. ![Manage Schedule](./images/use-case-diagrams/Time%20&%20Attendance/manage-schedule.png)
32. ![Request Leave](./images/use-case-diagrams/Time%20&%20Attendance/request-leave.png)
33. ![Shift Attendance](./images/use-case-diagrams/Time%20&%20Attendance/shift-attendance.png)
34. ![System](./images/use-case-diagrams/Time%20&%20Attendance/system.png)
35. ![Timesheet Manage](./images/use-case-diagrams/Time%20&%20Attendance/timesheet-manage.png)
36. ![View Leave](./images/use-case-diagrams/Time%20&%20Attendance/view-leave.png)

### Payroll & Benefits
37. ![Approve Adjustment](./images/use-case-diagrams/Payroll%20&%20Benefits/approve-adjustment.png)
38. ![Approve](./images/use-case-diagrams/Payroll%20&%20Benefits/approve.png)
39. ![Calculate](./images/use-case-diagrams/Payroll%20&%20Benefits/caculate.png)
40. ![Compensation Plan](./images/use-case-diagrams/Payroll%20&%20Benefits/compenstion-plan.png)
41. ![Create Plan](./images/use-case-diagrams/Payroll%20&%20Benefits/create-plan.png)
42. ![Define Structure](./images/use-case-diagrams/Payroll%20&%20Benefits/define-structure.png)
43. ![Enrollment](./images/use-case-diagrams/Payroll%20&%20Benefits/errollment.png)
44. ![Payslip](./images/use-case-diagrams/Payroll%20&%20Benefits/payslip.png)

### Performance
45. ![Complete Managee Review](./images/use-case-diagrams/Performance/compelete-managee-review.png)
46. ![Complete Self Review](./images/use-case-diagrams/Performance/complete-self-review.png)
47. ![Create Dev Plan](./images/use-case-diagrams/Performance/create-dev-plan.png)
48. ![Create Goal](./images/use-case-diagrams/Performance/create-goal.png)
49. ![Meeting](./images/use-case-diagrams/Performance/meeting.png)
50. ![Review Goal](./images/use-case-diagrams/Performance/review-goal.png)
51. ![Review](./images/use-case-diagrams/Performance/review.png)
52. ![Send Recognition](./images/use-case-diagrams/Performance/send-recogition.png)
53. ![Update Goal](./images/use-case-diagrams/Performance/update-goal.png)
54. ![View Dashboard](./images/use-case-diagrams/Performance/view-dashboard.png)

### Platform
55. ![Access Mobile](./images/use-case-diagrams/Platform/access-mobile.png)
56. ![Config](./images/use-case-diagrams/Platform/config.png)
57. ![Connect](./images/use-case-diagrams/Platform/connect.png)
58. ![Login](./images/use-case-diagrams/Platform/login.png)
59. ![Logout](./images/use-case-diagrams/Platform/logout.png)
60. ![Manage Role](./images/use-case-diagrams/Platform/manage-role.png)
61. ![Receive Noti](./images/use-case-diagrams/Platform/receive-noti.png)
62. ![Send Noti](./images/use-case-diagrams/Platform/send-noti.png)

### Compliance
63. ![Approval](./images/use-case-diagrams/Compliance/approval.png)
64. ![Government](./images/use-case-diagrams/Compliance/gorverment.png)
65. ![Permission](./images/use-case-diagrams/Compliance/permission.png)
66. ![Policy](./images/use-case-diagrams/Compliance/policy.png)
67. ![Security](./images/use-case-diagrams/Compliance/security.png)
68. ![Status](./images/use-case-diagrams/Compliance/status.png)

### Analytics
69. ![Analyze](./images/use-case-diagrams/Analytics/analyze.png)
70. ![Create Dashboard](./images/use-case-diagrams/Analytics/create-dashboard.png)
71. ![Create Report](./images/use-case-diagrams/Analytics/create-report.png)
72. ![Export](./images/use-case-diagrams/Analytics/export.png)
73. ![View Dashboard](./images/use-case-diagrams/Analytics/view-dashboard.png)
74. ![Workforce](./images/use-case-diagrams/Analytics/workforce.png)

### Projects
75. ![Allocate](./images/use-case-diagrams/Projects/allocate.png)
76. ![Assign](./images/use-case-diagrams/Projects/assign.png)
77. ![Create](./images/use-case-diagrams/Projects/create.png)
78. ![Track Project](./images/use-case-diagrams/Projects/track-project.png)
79. ![Track](./images/use-case-diagrams/Projects/track.png)
80. ![View](./images/use-case-diagrams/Projects/view.png)
