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
| GET | 🔴 `/roles` | None | status | None | Admin, HR |
| GET | 🔴 `/roles/{roleId}` | roleId | None | None | Admin, HR |
| POST | 🔴 `/roles` | None | None | `CreateRoleRequest` | Admin |
| PATCH | 🔴 `/roles/{roleId}` | roleId | None | `UpdateRoleRequest` | Admin |
| GET | 🔴 `/employees` | None | search, departmentId, positionId, status, page, pageSize | None | HR |
| GET | 🔴 `/employees/{employeeId}` | employeeId | includeDepartment, includePosition | None | HR, Self |
| POST | 🔴 `/employees` | None | None | `CreateEmployeeRequest` | HR |
| PATCH | 🔴 `/employees/{employeeId}` | employeeId | None | `UpdateEmployeeRequest` | HR |
| GET | 🔴 `/departments` | None | search, status, page, pageSize | None | User |
| GET | 🔴 `/departments/{departmentId}` | departmentId | includeEmployees, includePositions | None | User |
| POST | 🔴 `/departments` | None | None | `CreateDepartmentRequest` | HR |
| PATCH | 🔴 `/departments/{departmentId}` | departmentId | None | `UpdateDepartmentRequest` | HR |
| GET | 🔴 `/positions` | None | departmentId, search, status, page, pageSize | None | User |
| POST | 🔴 `/positions` | None | None | `CreatePositionRequest` | HR |
| PATCH | 🔴 `/positions/{positionId}` | positionId | None | `UpdatePositionRequest` | HR |

## 3. Recruitment Requirements

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/recruitment/requirements` | None | search, departmentId, status, priority, hiringManagerId, page, pageSize | None | HR |
| GET | 🔴 `/recruitment/requirements/{requirementId}` | requirementId | None | None | HR |
| POST | 🔴 `/recruitment/requirements` | None | None | `CreateRequirementRequest` | HR |
| PATCH | 🔴 `/recruitment/requirements/{requirementId}` | requirementId | None | `UpdateRequirementRequest` | HR |
| POST | 🔴 `/recruitment/requirements/{requirementId}/approve` | requirementId | None | `ApproveRequirementRequest` | HR |
| POST | 🔴 `/recruitment/requirements/{requirementId}/reject` | requirementId | None | `RejectRequirementRequest` | HR |
| DELETE | 🟡 `/recruitment/requirements/{requirementId}` | requirementId | None | None | HR |
| POST | 🟡 `/recruitment/requirements/{requirementId}/close` | requirementId | None | `CloseRequirementRequest` | HR |

## 4. Template Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/templates` | None | search, type, status, page, pageSize | None | HR |
| GET | 🔴 `/templates/{templateId}` | templateId | includeTasks | None | HR |
| POST | 🔴 `/templates` | None | None | `CreateTemplateRequest` | HR |
| PATCH | 🔴 `/templates/{templateId}` | templateId | None | `UpdateTemplateRequest` | HR |
| DELETE | 🔴 `/templates/{templateId}` | templateId | None | None | HR |
| POST | 🟡 `/templates/{templateId}/preview` | templateId | None | `TemplatePreviewRequest` | HR |
| GET | 🟡 `/templates/{templateId}/tasks` | templateId | None | None | HR |
| POST | 🟡 `/templates/{templateId}/tasks` | templateId | None | `CreateTemplateTaskRequest` | HR |
| PATCH | 🟡 `/templates/{templateId}/tasks/{taskId}` | templateId, taskId | None | `UpdateTemplateTaskRequest` | HR |
| POST | 🟢 `/templates/{templateId}/archive` | templateId | None | None | HR |
| POST | 🟢 `/templates/{templateId}/activate` | templateId | None | None | HR |

## 5. Job Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/jobs` | None | search, departmentId, status, location, employmentType, page, pageSize | None | HR |
| GET | 🔴 `/jobs/{jobId}` | jobId | includeApplications, includePublications | None | HR |
| POST | 🔴 `/jobs` | None | None | `CreateJobRequest` | HR |
| PATCH | 🔴 `/jobs/{jobId}` | jobId | None | `UpdateJobRequest` | HR |
| DELETE | 🟡 `/jobs/{jobId}` | jobId | None | None | HR |
| POST | 🟡 `/jobs/{jobId}/publish` | jobId | None | `PublishJobRequest` | HR |
| POST | 🟡 `/jobs/{jobId}/close` | jobId | None | `CloseJobRequest` | HR |
| POST | 🟡 `/jobs/{jobId}/archive` | jobId | None | None | HR |
| GET | 🟢 `/jobs/summary` | None | departmentId | None | HR |

## 6. Applications, Candidates & CV

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/applications` | None | search, jobId, stage, sourceId, ownerId, status, minAiScore, page, pageSize | None | HR |
| GET | 🔴 `/applications/{applicationId}` | applicationId | includeCandidate, includeCv, includeInterviews, includeOffer | None | HR |
| POST | 🔴 `/applications` | None | None | `CreateApplicationRequest` | HR |
| PATCH | 🔴 `/applications/{applicationId}` | applicationId | None | `UpdateApplicationRequest` | HR |
| POST | 🔴 `/applications/{applicationId}/stage` | applicationId | None | `ChangeApplicationStageRequest` | HR |
| POST | 🔴 `/applications/{applicationId}/reject` | applicationId | None | `RejectApplicationRequest` | HR |
| POST | 🔴 `/applications/{applicationId}/cv` | applicationId | None | multipart/form-data | HR |
| GET | 🔴 `/applications/{applicationId}/cv` | applicationId | None | None | HR |
| DELETE | 🟡 `/applications/{applicationId}` | applicationId | None | None | HR |
| POST | 🟡 `/applications/{applicationId}/assign-owner` | applicationId | None | `AssignApplicationOwnerRequest` | HR |
| POST | 🟡 `/applications/auto-filter` | None | jobId, minScore | `AutoFilterApplicationsRequest` | HR |
| GET | 🟡 `/candidates` | None | search, status, page, pageSize | None | HR |
| GET | 🟡 `/candidates/{candidateId}` | candidateId | includeApplications | None | HR |
| PATCH | 🟡 `/candidates/{candidateId}` | candidateId | None | `UpdateCandidateRequest` | HR |
| POST | 🟡 `/applications/{applicationId}/cv/parse` | applicationId | None | `ParseCvRequest` | HR |
| GET | 🟢 `/applications/summary` | None | jobId | None | HR |

## 7. Integration Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🟡 `/integrations` | None | search, type, provider, status, page, pageSize | None | Admin, HR |
| GET | 🟡 `/integrations/{integrationId}` | integrationId | includeHealth, includeRecentActivity | None | Admin, HR |
| POST | 🟡 `/integrations` | None | None | `CreateIntegrationRequest` | Admin, HR |
| PATCH | 🟡 `/integrations/{integrationId}` | integrationId | None | `UpdateIntegrationRequest` | Admin, HR |
| DELETE | 🟡 `/integrations/{integrationId}` | integrationId | None | None | Admin |
| POST | 🟡 `/integrations/{integrationId}/test` | integrationId | None | `TestIntegrationRequest` | Admin, HR |
| POST | 🟡 `/integrations/{integrationId}/connect` | integrationId | None | `ConnectIntegrationRequest` | Admin, HR |
| POST | 🟡 `/integrations/{integrationId}/disconnect` | integrationId | None | None | Admin, HR |
| POST | 🟡 `/integrations/{integrationId}/sync` | integrationId | None | Optional `SyncRequest` | Admin, HR |
| GET | 🟢 `/integrations/{integrationId}/health` | integrationId | None | None | Admin, HR |
| GET | 🟢 `/integrations/{integrationId}/activities` | integrationId | type, status, from, to, page, pageSize | None | Admin, HR |
| GET | 🟢 `/integrations/{integrationId}/messages` | integrationId | type, status, page, pageSize | None | Admin, HR |

## 8. Interview / Schedule

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/interviews` | None | applicationId, interviewerId, round, status, from, to, page, pageSize | None | HR, Interviewer |
| GET | 🔴 `/interviews/{interviewId}` | interviewId | includeParticipants, includeEvaluation, includeCalendarEvent | None | HR, Interviewer |
| POST | 🔴 `/interviews` | None | None | `CreateInterviewRequest` | HR |
| PATCH | 🔴 `/interviews/{interviewId}` | interviewId | None | `UpdateInterviewRequest` | HR |
| GET | 🔴 `/interviews/availability` | None | interviewerId, date, durationMinutes | None | HR |
| POST | 🔴 `/interviews/{interviewId}/send-invitation` | interviewId | None | `SendInterviewInvitationRequest` | HR |
| GET | 🔴 `/interviews/{interviewId}/evaluations` | interviewId | None | None | HR, Interviewer |
| POST | 🔴 `/interviews/{interviewId}/evaluations` | interviewId | None | `CreateInterviewEvaluationRequest` | Interviewer, HR |
| PATCH | 🔴 `/interviews/{interviewId}/evaluations/{evaluationId}` | interviewId, evaluationId | None | `UpdateInterviewEvaluationRequest` | Evaluation Owner |
| POST | 🔴 `/interviews/{interviewId}/decision` | interviewId | None | `HiringDecisionRequest` | HR |
| DELETE | 🟡 `/interviews/{interviewId}` | interviewId | None | None | HR |
| POST | 🟡 `/interviews/{interviewId}/cancel` | interviewId | None | `CancelInterviewRequest` | HR |
| POST | 🟡 `/interviews/{interviewId}/participants` | interviewId | None | `AddInterviewParticipantRequest` | HR |
| DELETE | 🟡 `/interviews/{interviewId}/participants/{employeeId}` | interviewId, employeeId | None | None | HR |
| POST | 🟡 `/interviews/{interviewId}/calendar-sync` | interviewId | None | `CalendarSyncRequest` | HR |

## 9. Offer Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/offers` | None | search, jobId, recruiterId, status, page, pageSize | None | HR |
| GET | 🔴 `/offers/{offerId}` | offerId | includeApplication, includeTemplate | None | HR |
| POST | 🔴 `/offers` | None | None | `CreateOfferRequest` | HR |
| PATCH | 🔴 `/offers/{offerId}` | offerId | None | `UpdateOfferRequest` | HR |
| POST | 🔴 `/offers/{offerId}/send` | offerId | None | `SendOfferRequest` | HR |
| POST | 🔴 `/offers/{offerId}/accept` | offerId | None | `OfferResponseRequest` | Candidate/SystemIntegration |
| POST | 🔴 `/offers/{offerId}/decline` | offerId | None | `OfferResponseRequest` | Candidate/SystemIntegration |
| DELETE | 🟡 `/offers/{offerId}` | offerId | None | None | HR |
| POST | 🟡 `/offers/{offerId}/resend` | offerId | None | Optional `ResendOfferRequest` | HR |
| POST | 🟡 `/offers/{offerId}/cancel` | offerId | None | `CancelOfferRequest` | HR |
| GET | 🟢 `/offers/summary` | None | jobId | None | HR |

## 10. Onboarding Management

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🔴 `/onboardings` | None | search, departmentId, status, startDateFrom, startDateTo, ownerId, page, pageSize | None | HR |
| GET | 🔴 `/onboardings/{onboardingId}` | onboardingId | includeTasks, includeApplication, includeTemplate | None | HR |
| POST | 🔴 `/onboardings` | None | None | `CreateOnboardingRequest` | HR |
| PATCH | 🔴 `/onboardings/{onboardingId}` | onboardingId | None | `UpdateOnboardingRequest` | HR |
| POST | 🔴 `/onboardings/{onboardingId}/send` | onboardingId | None | `SendOnboardingRequest` | HR |
| POST | 🔴 `/onboardings/{onboardingId}/complete` | onboardingId | None | `CompleteOnboardingRequest` | HR |
| POST | 🔴 `/onboardings/{onboardingId}/tasks/{taskId}/complete` | onboardingId, taskId | None | `CompleteTaskRequest` | Assigned Employee, HR |
| GET | 🟡 `/onboardings/{onboardingId}/tasks` | onboardingId | status | None | HR |
| POST | 🟡 `/onboardings/{onboardingId}/tasks` | onboardingId | None | `CreateOnboardingTaskRequest` | HR |
| PATCH | 🟡 `/onboardings/{onboardingId}/tasks/{taskId}` | onboardingId, taskId | None | `UpdateOnboardingTaskRequest` | HR |

## 11. Job Publication

| Method | Endpoint | Path parameters | Query / filters & Pagination | Request body | Authorize |
| --- | --- | --- | --- | --- | --- |
| GET | 🟡 `/jobs/{jobId}/publications` | jobId | provider, status, page, pageSize | None | HR |
| POST | 🟡 `/jobs/{jobId}/publications` | jobId | None | `CreateJobPublicationRequest` | HR |
| GET | 🟡 `/jobs/{jobId}/publications/{publicationId}` | jobId, publicationId | None | None | HR |
| PATCH | 🟡 `/jobs/{jobId}/publications/{publicationId}` | jobId, publicationId | None | `UpdateJobPublicationRequest` | HR |
| POST | 🟡 `/jobs/{jobId}/publications/{publicationId}/publish` | jobId, publicationId | None | None | HR |

