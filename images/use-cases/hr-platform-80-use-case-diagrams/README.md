# HR Platform — 80 UML Use Case Diagrams (Unique Relations)

Bản này đã cập nhật riêng nghiệp vụ cho từng sơ đồ:
- Số lượng `«include»` và `«extend»` thay đổi tùy use case.
- Không còn dùng cùng một template 3 include + 2 extend cho tất cả.
- Tất cả use case nằm trong system boundary; actor nằm bên ngoài.
- Chỉ dùng các actor từ use case tổng.

# HR Platform — 80 UML Use Case Diagrams

Each PNG is a separate UML use case diagram. Folders are organized as `Module/Feature`.

Notation:
- Solid line: actor association
- Blue dashed arrow from the main use case: `«include»`
- Orange dashed arrow toward the main use case: `«extend»`

## Core HR
### Employee
- 01. Create Employee Profile — `Core HR/Employee/01-create-employee-profile.png`
- 02. View Employee Profile — `Core HR/Employee/02-view-employee-profile.png`
- 03. Update Employee Profile — `Core HR/Employee/03-update-employee-profile.png`

### Documents
- 04. Upload Document — `Core HR/Documents/04-upload-document.png`
- 05. View Document — `Core HR/Documents/05-view-document.png`

### Organization
- 06. Create Department — `Core HR/Organization/06-create-department.png`
- 07. Create Position — `Core HR/Organization/07-create-position.png`
- 08. View Organization Chart — `Core HR/Organization/08-view-organization-chart.png`

### Employee Experience
- 09. Publish Announcement — `Core HR/Employee Experience/09-publish-announcement.png`
- 10. View Company Directory — `Core HR/Employee Experience/10-view-company-directory.png`


## Workforce Tracking
### Activity Monitoring
- 11. Start Activity Tracking — `Workforce Tracking/Activity Monitoring/11-start-activity-tracking.png`
- 12. Review Productivity Summary — `Workforce Tracking/Activity Monitoring/12-review-productivity-summary.png`

### Computer Monitoring
- 13. Track Application Usage — `Workforce Tracking/Computer Monitoring/13-track-application-usage.png`
- 14. Review Computer Activity — `Workforce Tracking/Computer Monitoring/14-review-computer-activity.png`

### Location Tracking
- 15. Start Location Tracking — `Workforce Tracking/Location Tracking/15-start-location-tracking.png`
- 16. View Employee Location — `Workforce Tracking/Location Tracking/16-view-employee-location.png`

### Field Operations
- 17. Assign Field Job — `Workforce Tracking/Field Operations/17-assign-field-job.png`
- 18. Submit Field Report — `Workforce Tracking/Field Operations/18-submit-field-report.png`


## Recruitment
### Hiring
- 19. Create Job Requisition — `Recruitment/Hiring/19-create-job-requisition.png`
- 20. Publish Job Opening — `Recruitment/Hiring/20-publish-job-opening.png`
- 21. Screen Candidate — `Recruitment/Hiring/21-screen-candidate.png`
- 22. Create Job Offer — `Recruitment/Hiring/22-create-job-offer.png`

### Communication
- 23. Send Candidate Email — `Recruitment/Communication/23-send-candidate-email.png`
- 24. Record Candidate Communication — `Recruitment/Communication/24-record-candidate-communication.png`

### Onboarding
- 25. Create Onboarding Plan — `Recruitment/Onboarding/25-create-onboarding-plan.png`
- 26. Complete Onboarding — `Recruitment/Onboarding/26-complete-onboarding.png`


## Time & Attendance
### Attendance
- 27. Check In — `Time & Attendance/Attendance/27-check-in.png`
- 28. Check Out — `Time & Attendance/Attendance/28-check-out.png`
- 29. View Attendance Record — `Time & Attendance/Attendance/29-view-attendance-record.png`

### Time Management
- 30. Create Timesheet — `Time & Attendance/Time Management/30-create-timesheet.png`
- 31. Approve Timesheet — `Time & Attendance/Time Management/31-approve-timesheet.png`

### Scheduling
- 32. Create Work Schedule — `Time & Attendance/Scheduling/32-create-work-schedule.png`
- 33. Assign Shift — `Time & Attendance/Scheduling/33-assign-shift.png`

### Leave
- 34. Request Leave — `Time & Attendance/Leave/34-request-leave.png`
- 35. Approve Leave Request — `Time & Attendance/Leave/35-approve-leave-request.png`
- 36. View Leave Balance — `Time & Attendance/Leave/36-view-leave-balance.png`


## Payroll & Benefits
### Payroll
- 37. Calculate Payroll — `Payroll & Benefits/Payroll/37-calculate-payroll.png`
- 38. Approve Payroll — `Payroll & Benefits/Payroll/38-approve-payroll.png`
- 39. Generate Payslip — `Payroll & Benefits/Payroll/39-generate-payslip.png`

### Benefits
- 40. Create Benefit Plan — `Payroll & Benefits/Benefits/40-create-benefit-plan.png`
- 41. Enroll in Benefit — `Payroll & Benefits/Benefits/41-enroll-in-benefit.png`

### Compensation
- 42. Define Salary Structure — `Payroll & Benefits/Compensation/42-define-salary-structure.png`
- 43. Create Compensation Plan — `Payroll & Benefits/Compensation/43-create-compensation-plan.png`
- 44. Approve Salary Adjustment — `Payroll & Benefits/Compensation/44-approve-salary-adjustment.png`


## Performance
### Reviews
- 45. Create Review Cycle — `Performance/Reviews/45-create-review-cycle.png`
- 46. Complete Self Review — `Performance/Reviews/46-complete-self-review.png`
- 47. Complete Manager Review — `Performance/Reviews/47-complete-manager-review.png`

### Goals
- 48. Create Goal — `Performance/Goals/48-create-goal.png`
- 49. Update Goal Progress — `Performance/Goals/49-update-goal-progress.png`
- 50. Review Goal — `Performance/Goals/50-review-goal.png`

### Coaching
- 51. Schedule One-on-One Meeting — `Performance/Coaching/51-schedule-one-on-one-meeting.png`
- 52. Create Development Plan — `Performance/Coaching/52-create-development-plan.png`

### Recognition
- 53. Send Employee Recognition — `Performance/Recognition/53-send-employee-recognition.png`

### Insights
- 54. View Performance Dashboard — `Performance/Insights/54-view-performance-dashboard.png`


## Platform
### Integration
- 55. Connect External System — `Platform/Integration/55-connect-external-system.png`
- 56. Configure API Integration — `Platform/Integration/56-configure-api-integration.png`

### Authentication
- 57. Log In — `Platform/Authentication/57-log-in.png`
- 58. Log Out — `Platform/Authentication/58-log-out.png`
- 59. Manage User Roles — `Platform/Authentication/59-manage-user-roles.png`

### Mobile
- 60. Access Mobile Application — `Platform/Mobile/60-access-mobile-application.png`
- 61. Receive Push Notification — `Platform/Mobile/61-receive-push-notification.png`

### Notifications
- 62. Send Notification — `Platform/Notifications/62-send-notification.png`


## Compliance
### Compliance Management
- 63. Define Compliance Policy — `Compliance/Compliance Management/63-define-compliance-policy.png`
- 64. Track Compliance Status — `Compliance/Compliance Management/64-track-compliance-status.png`

### Governance
- 65. Define Governance Rule — `Compliance/Governance/65-define-governance-rule.png`
- 66. Manage Approval Workflow — `Compliance/Governance/66-manage-approval-workflow.png`

### Security
- 67. Manage Access Permission — `Compliance/Security/67-manage-access-permission.png`
- 68. Monitor Security Event — `Compliance/Security/68-monitor-security-event.png`


## Analytics
### Reporting
- 69. Create Report — `Analytics/Reporting/69-create-report.png`
- 70. Export Report — `Analytics/Reporting/70-export-report.png`

### Dashboards
- 71. View Dashboard — `Analytics/Dashboards/71-view-dashboard.png`
- 72. Create Dashboard — `Analytics/Dashboards/72-create-dashboard.png`

### Data Analytics
- 73. Analyze Workforce Data — `Analytics/Data Analytics/73-analyze-workforce-data.png`
- 74. Analyze Performance Data — `Analytics/Data Analytics/74-analyze-performance-data.png`


## Projects
### Project Management
- 75. Create Project — `Projects/Project Management/75-create-project.png`
- 76. Assign Project Member — `Projects/Project Management/76-assign-project-member.png`
- 77. Track Project Progress — `Projects/Project Management/77-track-project-progress.png`

### Resource Management
- 78. View Resource Availability — `Projects/Resource Management/78-view-resource-availability.png`
- 79. Allocate Resource — `Projects/Resource Management/79-allocate-resource.png`

### Financial Control
- 80. Track Project Cost — `Projects/Financial Control/80-track-project-cost.png`

