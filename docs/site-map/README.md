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

    Recruitment --> JobList["Job List"]
    JobList --> JobDetails["Job Details"]

    Recruitment --> CandidateList["Candidate List"]
    CandidateList --> CandidateProfile["Candidate Profile"]

    Recruitment --> InterviewSchedule["Interview Schedule"]
    Recruitment --> OnboardingTasks["Onboarding Tasks"]

    %% =========================
    %% Time & Attendance
    %% =========================
    HR --> Time["Time & Attendance"]

    Time --> AttendanceDashboard["Attendance Dashboard"]
    Time --> AttendanceLog["Attendance Log"]
    Time --> LeaveRequests["Leave Requests"]
    Time --> LeaveBalance["Leave Balance"]
    Time --> ShiftSchedule["Shift Schedule"]
    Time --> Clock["Clock In /Clock Out"]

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
