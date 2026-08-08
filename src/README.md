# HR Platform API Endpoints — Implementation Priority

## 1. Auth

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| POST | 🔴 `/auth/login` | None | None | `LoginRequest` | None |
| POST | 🔴 `/auth/logout` | None | allDevices | Optional `LogoutRequest` | User |
| POST | 🔴 `/auth/refresh-token` | None | None | `RefreshTokenRequest` | None |
| POST | 🟡 `/auth/forgot-password` | None | None | `ForgotPasswordRequest` | None |
| POST | 🟡 `/auth/reset-password` | None | None | `ResetPasswordRequest` | None |
| GET | 🟡 `/auth/microsoft/login` | None | redirectUri | None | None |
| GET | 🟡 `/auth/microsoft/callback` | None | code, state | None | None |

## 2. Role & Organization

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/roles` | None | status | None | Admin, HRManager |
| GET | 🔴 `/roles/{roleId}` | roleId | None | None | Admin, HRManager |
| POST | 🔴 `/roles` | None | None | `CreateRoleRequest` | Admin |
| PATCH | 🔴 `/roles/{roleId}` | roleId | None | `UpdateRoleRequest` | Admin |
| GET | 🔴 `/employees` | None | search, departmentId, positionId, status, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/employees/{employeeId}` | employeeId | includeDepartment, includePosition | None | HR, HRManager, Self |
| POST | 🔴 `/employees` | None | None | `CreateEmployeeRequest` | HR, HRManager |
| PATCH | 🔴 `/employees/{employeeId}` | employeeId | None | `UpdateEmployeeRequest` | HR, HRManager |
| GET | 🔴 `/departments` | None | search, status, page, pageSize | None | User |
| GET | 🔴 `/departments/{departmentId}` | departmentId | includeEmployees, includePositions | None | User |
| POST | 🔴 `/departments` | None | None | `CreateDepartmentRequest` | HR Manager |
| PATCH | 🔴 `/departments/{departmentId}` | departmentId | None | `UpdateDepartmentRequest` | HR Manager |
| GET | 🔴 `/positions` | None | departmentId, search, status, page, pageSize | None | User |
| POST | 🔴 `/positions` | None | None | `CreatePositionRequest` | HR Manager |
| PATCH | 🔴 `/positions/{positionId}` | positionId | None | `UpdatePositionRequest` | HR Manager |

## 3. Recruitment Requirements

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/recruitment/requirements` | None | search, departmentId, status, priority, hiringManagerId, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/recruitment/requirements/{requirementId}` | requirementId | None | None | HR, HRManager |
| POST | 🔴 `/recruitment/requirements` | None | None | `CreateRequirementRequest` | HR, HRManager |
| PATCH | 🔴 `/recruitment/requirements/{requirementId}` | requirementId | None | `UpdateRequirementRequest` | HR, HRManager |
| POST | 🔴 `/recruitment/requirements/{requirementId}/approve` | requirementId | None | `ApproveRequirementRequest` | HR Manager |
| POST | 🔴 `/recruitment/requirements/{requirementId}/reject` | requirementId | None | `RejectRequirementRequest` | HR Manager |
| DELETE | 🟡 `/recruitment/requirements/{requirementId}` | requirementId | None | None | HR Manager |
| POST | 🟡 `/recruitment/requirements/{requirementId}/close` | requirementId | None | `CloseRequirementRequest` | HR, HRManager |

## 4. Template Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/templates` | None | search, type, status, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/templates/{templateId}` | templateId | includeTasks | None | HR, HRManager |
| POST | 🔴 `/templates` | None | None | `CreateTemplateRequest` | HR, HRManager |
| PATCH | 🔴 `/templates/{templateId}` | templateId | None | `UpdateTemplateRequest` | HR, HRManager |
| DELETE | 🔴 `/templates/{templateId}` | templateId | None | None | HR Manager |
| POST | 🟡 `/templates/{templateId}/preview` | templateId | None | `TemplatePreviewRequest` | HR, HRManager |
| GET | 🟡 `/templates/{templateId}/tasks` | templateId | None | None | HR, HRManager |
| POST | 🟡 `/templates/{templateId}/tasks` | templateId | None | `CreateTemplateTaskRequest` | HR, HRManager |
| PATCH | 🟡 `/templates/{templateId}/tasks/{taskId}` | templateId, taskId | None | `UpdateTemplateTaskRequest` | HR, HRManager |
| POST | 🟢 `/templates/{templateId}/archive` | templateId | None | None | HR, HRManager |
| POST | 🟢 `/templates/{templateId}/activate` | templateId | None | None | HR, HRManager |

## 5. Job Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/jobs` | None | search, departmentId, status, location, employmentType, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/jobs/{jobId}` | jobId | includeApplications, includePublications | None | HR, HRManager |
| POST | 🔴 `/jobs` | None | None | `CreateJobRequest` | HR, HRManager |
| PATCH | 🔴 `/jobs/{jobId}` | jobId | None | `UpdateJobRequest` | HR, HRManager |
| DELETE | 🟡 `/jobs/{jobId}` | jobId | None | None | HR Manager |
| POST | 🟡 `/jobs/{jobId}/publish` | jobId | None | `PublishJobRequest` | HR, HRManager |
| POST | 🟡 `/jobs/{jobId}/close` | jobId | None | `CloseJobRequest` | HR, HRManager |
| POST | 🟡 `/jobs/{jobId}/archive` | jobId | None | None | HR, HRManager |
| GET | 🟢 `/jobs/summary` | None | departmentId | None | HR, HRManager |

## 6. Applications, Candidates & CV

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/applications` | None | search, jobId, stage, sourceId, ownerId, status, minAiScore, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/applications/{applicationId}` | applicationId | includeCandidate, includeCv, includeInterviews, includeOffer | None | HR, HRManager |
| POST | 🔴 `/applications` | None | None | `CreateApplicationRequest` | HR, HRManager |
| PATCH | 🔴 `/applications/{applicationId}` | applicationId | None | `UpdateApplicationRequest` | HR, HRManager |
| POST | 🔴 `/applications/{applicationId}/stage` | applicationId | None | `ChangeApplicationStageRequest` | HR, HRManager |
| POST | 🔴 `/applications/{applicationId}/reject` | applicationId | None | `RejectApplicationRequest` | HR, HRManager |
| POST | 🔴 `/applications/{applicationId}/cv` | applicationId | None | multipart/form-data | HR, HRManager |
| GET | 🔴 `/applications/{applicationId}/cv` | applicationId | None | None | HR, HRManager |
| DELETE | 🟡 `/applications/{applicationId}` | applicationId | None | None | HR Manager |
| POST | 🟡 `/applications/{applicationId}/assign-owner` | applicationId | None | `AssignApplicationOwnerRequest` | HR, HRManager |
| POST | 🟡 `/applications/auto-filter` | None | jobId, minScore | `AutoFilterApplicationsRequest` | HR, HRManager |
| GET | 🟡 `/candidates` | None | search, status, page, pageSize | None | HR, HRManager |
| GET | 🟡 `/candidates/{candidateId}` | candidateId | includeApplications | None | HR, HRManager |
| PATCH | 🟡 `/candidates/{candidateId}` | candidateId | None | `UpdateCandidateRequest` | HR, HRManager |
| POST | 🟡 `/applications/{applicationId}/cv/parse` | applicationId | None | `ParseCvRequest` | HR, HRManager |
| GET | 🟢 `/applications/summary` | None | jobId | None | HR, HRManager |

## 7. Integration Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🟡 `/integrations` | None | search, type, provider, status, page, pageSize | None | HR Manager, Admin |
| GET | 🟡 `/integrations/{integrationId}` | integrationId | includeHealth, includeRecentActivity | None | HR Manager, Admin |
| POST | 🟡 `/integrations` | None | None | `CreateIntegrationRequest` | Admin, HRManager |
| PATCH | 🟡 `/integrations/{integrationId}` | integrationId | None | `UpdateIntegrationRequest` | Admin, HRManager |
| DELETE | 🟡 `/integrations/{integrationId}` | integrationId | None | None | Admin |
| POST | 🟡 `/integrations/{integrationId}/test` | integrationId | None | `TestIntegrationRequest` | Admin, HRManager |
| POST | 🟡 `/integrations/{integrationId}/connect` | integrationId | None | `ConnectIntegrationRequest` | Admin, HRManager |
| POST | 🟡 `/integrations/{integrationId}/disconnect` | integrationId | None | None | Admin, HRManager |
| POST | 🟡 `/integrations/{integrationId}/sync` | integrationId | None | Optional `SyncRequest` | Admin, HRManager |
| GET | 🟢 `/integrations/{integrationId}/health` | integrationId | None | None | Admin, HRManager |
| GET | 🟢 `/integrations/{integrationId}/activities` | integrationId | type, status, from, to, page, pageSize | None | Admin, HRManager |
| GET | 🟢 `/integrations/{integrationId}/messages` | integrationId | type, status, page, pageSize | None | Admin, HRManager |

## 8. Interview / Schedule

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/interviews` | None | applicationId, interviewerId, round, status, from, to, page, pageSize | None | HR, HRManager, Interviewer |
| GET | 🔴 `/interviews/{interviewId}` | interviewId | includeParticipants, includeEvaluation, includeCalendarEvent | None | HR, HRManager, Interviewer |
| POST | 🔴 `/interviews` | None | None | `CreateInterviewRequest` | HR, HR Manager |
| PATCH | 🔴 `/interviews/{interviewId}` | interviewId | None | `UpdateInterviewRequest` | HR, HR Manager |
| GET | 🔴 `/interviews/availability` | None | interviewerId, date, durationMinutes | None | HR, HR Manager |
| POST | 🔴 `/interviews/{interviewId}/send-invitation` | interviewId | None | `SendInterviewInvitationRequest` | HR, HR Manager |
| GET | 🔴 `/interviews/{interviewId}/evaluations` | interviewId | None | None | HR, HRManager, Interviewer |
| POST | 🔴 `/interviews/{interviewId}/evaluations` | interviewId | None | `CreateInterviewEvaluationRequest` | Interviewer, HR Manager |
| PATCH | 🔴 `/interviews/{interviewId}/evaluations/{evaluationId}` | interviewId, evaluationId | None | `UpdateInterviewEvaluationRequest` | Evaluation Owner |
| POST | 🔴 `/interviews/{interviewId}/decision` | interviewId | None | `HiringDecisionRequest` | HR Manager |
| DELETE | 🟡 `/interviews/{interviewId}` | interviewId | None | None | HR, HR Manager |
| POST | 🟡 `/interviews/{interviewId}/cancel` | interviewId | None | `CancelInterviewRequest` | HR, HR Manager |
| POST | 🟡 `/interviews/{interviewId}/participants` | interviewId | None | `AddInterviewParticipantRequest` | HR, HR Manager |
| DELETE | 🟡 `/interviews/{interviewId}/participants/{employeeId}` | interviewId, employeeId | None | None | HR, HR Manager |
| POST | 🟡 `/interviews/{interviewId}/calendar-sync` | interviewId | None | `CalendarSyncRequest` | HR, HR Manager |

## 9. Offer Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/offers` | None | search, jobId, recruiterId, status, page, pageSize | None | HR, HR Manager |
| GET | 🔴 `/offers/{offerId}` | offerId | includeApplication, includeTemplate | None | HR, HR Manager |
| POST | 🔴 `/offers` | None | None | `CreateOfferRequest` | HR, HR Manager |
| PATCH | 🔴 `/offers/{offerId}` | offerId | None | `UpdateOfferRequest` | HR, HR Manager |
| POST | 🔴 `/offers/{offerId}/send` | offerId | None | `SendOfferRequest` | HR, HR Manager |
| POST | 🔴 `/offers/{offerId}/accept` | offerId | None | `OfferResponseRequest` | Candidate/SystemIntegration |
| POST | 🔴 `/offers/{offerId}/decline` | offerId | None | `OfferResponseRequest` | Candidate/SystemIntegration |
| DELETE | 🟡 `/offers/{offerId}` | offerId | None | None | HR Manager |
| POST | 🟡 `/offers/{offerId}/resend` | offerId | None | Optional `ResendOfferRequest` | HR, HR Manager |
| POST | 🟡 `/offers/{offerId}/cancel` | offerId | None | `CancelOfferRequest` | HR, HR Manager |
| GET | 🟢 `/offers/summary` | None | jobId | None | HR, HR Manager |

## 10. Onboarding Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/onboardings` | None | search, departmentId, status, startDateFrom, startDateTo, ownerId, page, pageSize | None | HR, HRManager |
| GET | 🔴 `/onboardings/{onboardingId}` | onboardingId | includeTasks, includeApplication, includeTemplate | None | HR, HRManager |
| POST | 🔴 `/onboardings` | None | None | `CreateOnboardingRequest` | HR, HRManager |
| PATCH | 🔴 `/onboardings/{onboardingId}` | onboardingId | None | `UpdateOnboardingRequest` | HR, HRManager |
| POST | 🔴 `/onboardings/{onboardingId}/send` | onboardingId | None | `SendOnboardingRequest` | HR, HRManager |
| POST | 🔴 `/onboardings/{onboardingId}/complete` | onboardingId | None | `CompleteOnboardingRequest` | HR, HRManager |
| POST | 🔴 `/onboardings/{onboardingId}/tasks/{taskId}/complete` | onboardingId, taskId | None | `CompleteTaskRequest` | Assigned Employee, HR |
| GET | 🟡 `/onboardings/{onboardingId}/tasks` | onboardingId | status | None | HR, HRManager |
| POST | 🟡 `/onboardings/{onboardingId}/tasks` | onboardingId | None | `CreateOnboardingTaskRequest` | HR, HRManager |
| PATCH | 🟡 `/onboardings/{onboardingId}/tasks/{taskId}` | onboardingId, taskId | None | `UpdateOnboardingTaskRequest` | HR, HRManager |

## 11. Job Publication

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🟡 `/jobs/{jobId}/publications` | jobId | provider, status, page, pageSize | None | HR, HRManager |
| POST | 🟡 `/jobs/{jobId}/publications` | jobId | None | `CreateJobPublicationRequest` | HR, HRManager |
| GET | 🟡 `/jobs/{jobId}/publications/{publicationId}` | jobId, publicationId | None | None | HR, HRManager |
| PATCH | 🟡 `/jobs/{jobId}/publications/{publicationId}` | jobId, publicationId | None | `UpdateJobPublicationRequest` | HR, HRManager |
| POST | 🟡 `/jobs/{jobId}/publications/{publicationId}/publish` | jobId, publicationId | None | None | HR, HRManager |
