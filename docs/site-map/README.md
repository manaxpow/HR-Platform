# Site Maps

```mermaid
flowchart TB

    HR["HR Platform"]

    %% =========================
    %% Dashboard
    %% =========================
    Dashboard["Dashboard"]
    HR --> Dashboard

    Dashboard --> DashboardOverview["Dashboard Overview"]
    Dashboard --> MyDashboard["My Dashboard"]
    Dashboard --> TeamDashboard["Team Dashboard"]
    Dashboard --> ExecutiveDashboard["Executive Dashboard"]
    Dashboard --> RecentActivities["Recent Activities"]

    %% =========================
    %% People
    %% =========================
    People["People"]
    HR --> People

    People --> EmployeeDirectory["Employee Directory"]
    People --> EmployeeProfile["Employee Profile"]
    People --> EmployeeDetails["Employee Details"]
    People --> OrganizationChart["Organization Chart"]
    People --> Departments["Departments"]
    People --> Positions["Positions"]
    People --> EmployeeDocuments["Employee Documents"]
    People --> CompanyPolicies["Company Policies"]

    %% =========================
    %% Recruitment
    %% =========================
    Recruitment["Recruitment"]
    HR --> Recruitment

    Recruitment --> JobList["Job List"]
    Recruitment --> JobDetails["Job Details"]
    Recruitment --> CandidateList["Candidate List"]
    Recruitment --> CandidateProfile["Candidate Profile"]
    Recruitment --> InterviewSchedule["Interview Schedule"]
    Recruitment --> OnboardingTasks["Onboarding Tasks"]

    %% =========================
    %% Time & Attendance
    %% =========================
    Time["Time & Attendance"]
    HR --> Time

    Time --> AttendanceDashboard["Attendance Dashboard"]
    Time --> Clock["Clock In / Clock Out"]
    Time --> AttendanceLog["Attendance Log"]
    Time --> LeaveRequests["Leave Requests"]
    Time --> LeaveBalance["Leave Balance"]
    Time --> ShiftSchedule["Shift Schedule"]

    %% =========================
    %% Tracking
    %% =========================
    Tracking["Tracking"]
    HR --> Tracking

    Tracking --> TimeTracking["Time Tracking"]
    Tracking --> Timesheets["Timesheets"]
    Tracking --> ActivityMonitoring["Activity Monitoring"]
    Tracking --> Screenshots["Screenshots"]
    Tracking --> ProductivityReport["Productivity Report"]
    Tracking --> GPSTracking["GPS Tracking"]

    %% =========================
    %% Projects
    %% =========================
    Projects["Projects"]
    HR --> Projects

    Projects --> ProjectList["Project List"]
    Projects --> ProjectDetails["Project Details"]
    Projects --> TaskBoard["Task Board (Kanban)"]
    Projects --> MyTasks["My Tasks"]
    Projects --> TimesheetApproval["Timesheet Approval"]
    Projects --> ProjectReports["Project Reports"]

    %% =========================
    %% Performance
    %% =========================
    Performance["Performance"]
    HR --> Performance

    Performance --> Goals["Goals"]
    Performance --> PerformanceReviews["Performance Reviews"]
    Performance --> GiveFeedback["Give Feedback"]
    Performance --> OneOnOne["1-on-1 Meetings"]
    Performance --> PerformanceInsights["Performance Insights"]

    %% =========================
    %% Payroll
    %% =========================
    Payroll["Payroll"]
    HR --> Payroll

    Payroll --> PayrollRun["Payroll Run"]
    Payroll --> Payslips["Payslips"]
    Payroll --> Benefits["Benefits"]
    Payroll --> PayrollReports["Payroll Reports"]

    %% =========================
    %% Reports
    %% =========================
    Reports["Reports & Analytics"]
    HR --> Reports

    Reports --> ReportsCenter["Reports Center"]
    Reports --> AnalyticsDashboard["Analytics Dashboard"]

    %% =========================
    %% Account
    %% =========================
    Account["Account & Settings"]
    HR --> Account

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