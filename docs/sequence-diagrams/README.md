# Recruitment System — Sequence Diagrams

## Sequence Diagram Overview

```mermaid
flowchart TB
    S1["SEQ-01<br/>Login"]
    --> S2["SEQ-02<br/>Approve Recruitment Requirement"]
    --> S3["SEQ-03<br/>Create & Publish Job"]
    --> S4["SEQ-04<br/>Receive Application + Upload / Parse CV"]
    --> S5["SEQ-05<br/>Change Application Stage / Reject"]
    --> S6["SEQ-06<br/>Schedule Interview + Check Calendar + Send Invitation"]
    --> S7["SEQ-07<br/>Interview Evaluation + Decision"]
    --> S8["SEQ-08<br/>Create & Send Offer"]
    --> S9["SEQ-09<br/>Offer Response + Start Onboarding"]

    S10["SEQ-10<br/>Connect / Sync External Integration"]

    S10 -.-> S3
    S10 -.-> S4
    S10 -.-> S6
    S10 -.-> S8
    S10 -.-> S9
```

## SEQ-01 — Login

**Main endpoint:** `POST /auth/login`

```mermaid
sequenceDiagram
    autonumber

    actor User
    participant UI as Login UI
    participant API as Auth API
    participant Auth as Auth Service
    participant DB as Database

    User->>UI: Enter username/email + password
    UI->>API: POST /auth/login
    API->>Auth: authenticate(credentials)
    Auth->>DB: Find UserAccount
    DB-->>Auth: Account + Role + Employee

    alt Account not found or password invalid
        Auth-->>API: Authentication failed
        API-->>UI: 401 Unauthorized
        UI-->>User: Show login error
    else Account inactive
        Auth-->>API: Account inactive
        API-->>UI: 403 Forbidden
        UI-->>User: Show account inactive
    else Valid account
        Auth->>Auth: Generate access token
        Auth->>Auth: Generate refresh token
        Auth->>DB: Update last_login_at
        Auth-->>API: Tokens + User + Role
        API-->>UI: 200 LoginResponse
        UI-->>User: Open Recruitment Dashboard
    end
```

## SEQ-02 — Approve Recruitment Requirement

**Main endpoints:** 
- `GET /recruitment/requirements/{requirementId}`
- `POST /recruitment/requirements/{requirementId}/approve`
- `POST /recruitment/requirements/{requirementId}/reject`

```mermaid
sequenceDiagram
    autonumber

    actor HRM as HR Manager
    participant UI as Requirement UI
    participant API as Requirement API
    participant Service as Requirement Service
    participant DB as Database

    HRM->>UI: Open requirement detail
    UI->>API: GET /recruitment/requirements/{id}
    API->>Service: getRequirement(id)
    Service->>DB: Find requirement
    DB-->>Service: Requirement
    Service-->>API: Requirement detail
    API-->>UI: 200 Requirement

    HRM->>UI: Review requirement

    alt Approve
        UI->>API: POST /requirements/{id}/approve
        API->>Service: approveRequirement(id, HRM)
        Service->>DB: Load current status
        DB-->>Service: Requirement

        alt Status is Pending
            Service->>DB: Update status = APPROVED
            Service-->>API: Approved requirement
            API-->>UI: 200 Approved
        else Invalid state
            Service-->>API: Invalid transition
            API-->>UI: 409 Conflict
        end

    else Reject
        HRM->>UI: Enter rejection reason
        UI->>API: POST /requirements/{id}/reject
        API->>Service: rejectRequirement(id, reason)
        Service->>DB: Update status = REJECTED
        Service-->>API: Rejected requirement
        API-->>UI: 200 Rejected
    end
```

## SEQ-03 — Create & Publish Job

**Main endpoints:** 
- `POST /jobs`
- `PATCH /jobs/{jobId}`
- `POST /jobs/{jobId}/publish`

```mermaid
sequenceDiagram
    autonumber

    actor HR
    participant UI as Job Management UI
    participant API as Job API
    participant Service as Job Service
    participant DB as Database
    participant Publish as Publication Service

    HR->>UI: Select approved requirement
    HR->>UI: Enter job information
    UI->>API: POST /jobs
    API->>Service: createJob(request)

    Service->>DB: Load requirement
    DB-->>Service: Requirement

    alt Requirement not approved
        Service-->>API: Requirement invalid
        API-->>UI: 409 Conflict
    else Requirement approved
        Service->>DB: Create Job(status=DRAFT)
        DB-->>Service: Job
        Service-->>API: Created Job
        API-->>UI: 201 Job
    end

    opt HR edits job
        HR->>UI: Edit job details
        UI->>API: PATCH /jobs/{jobId}
        API->>Service: updateJob()
        Service->>DB: Update Job
        DB-->>Service: Updated Job
        Service-->>API: Job
        API-->>UI: 200 Job
    end

    HR->>UI: Publish job
    UI->>API: POST /jobs/{jobId}/publish
    API->>Service: publishJob(jobId)
    Service->>DB: Validate and load Job
    DB-->>Service: Job

    alt Job invalid/incomplete
        Service-->>API: Validation error
        API-->>UI: 400 Bad Request
    else Valid
        Service->>DB: status = PUBLISHED, published_at = now
        Service->>Publish: Prepare publication if external channels selected
        Publish-->>Service: Publication result
        Service-->>API: Published Job
        API-->>UI: 200 Published
    end
```

## SEQ-04 — Receive Application + Upload / Parse CV

**Main endpoints:** 
- `POST /applications`
- `POST /applications/{applicationId}/cv`
- `POST /applications/{applicationId}/cv/parse`

```mermaid
sequenceDiagram
    autonumber

    actor HR
    participant UI as Application UI
    participant API as Application API
    participant App as Application Service
    participant CV as CV Service
    participant AI as CV Parser / AI Service
    participant DB as Database
    participant Storage as File Storage

    HR->>UI: Select Job / receive candidate CV
    HR->>UI: Upload CV + candidate information
    UI->>API: POST /applications
    API->>App: createApplication(request)

    App->>DB: Find candidate by email/phone
    DB-->>App: Candidate or empty

    alt Candidate does not exist
        App->>DB: Create Candidate
        DB-->>App: Candidate
    end

    App->>DB: Create Application(stage=SCREENING)
    DB-->>App: Application
    App-->>API: Application
    API-->>UI: 201 Application

    UI->>API: POST /applications/{id}/cv
    API->>CV: uploadCV(applicationId, file)
    CV->>Storage: Store CV file
    Storage-->>CV: file_url
    CV->>DB: Create CV record
    DB-->>CV: CV
    CV-->>API: CV metadata
    API-->>UI: 201 CV

    UI->>API: POST /applications/{id}/cv/parse
    API->>CV: parseCV(applicationId)
    CV->>Storage: Read CV
    Storage-->>CV: CV file
    CV->>AI: Parse CV + evaluate against Job
    AI-->>CV: Candidate data + skills + experience + score

    CV->>DB: Update Candidate parsed information
    CV->>DB: Update Application.ai_score
    CV->>DB: Update CV.parsed_content
    CV-->>API: Parse result
    API-->>UI: 200 Parsed CV + AI score
```

## SEQ-05 — Change Application Stage / Reject

**Main endpoints:** 
- `POST /applications/{applicationId}/stage`
- `POST /applications/{applicationId}/reject`

```mermaid
sequenceDiagram
    autonumber

    actor HR
    participant UI as Recruitment Pipeline UI
    participant API as Application API
    participant Service as Application Service
    participant DB as Database
    participant Notify as Notification Service

    HR->>UI: Move candidate to another stage
    UI->>API: POST /applications/{id}/stage
    API->>Service: changeStage(id, targetStage)

    Service->>DB: Load Application
    DB-->>Service: Application + current stage
    Service->>Service: Validate stage transition

    alt Transition invalid
        Service-->>API: Invalid transition
        API-->>UI: 409 Conflict
    else Transition valid
        Service->>DB: Update Application.stage
        DB-->>Service: Updated Application
        Service-->>API: Application
        API-->>UI: 200 Updated
    end

    opt HR rejects candidate
        HR->>UI: Reject candidate + reason
        UI->>API: POST /applications/{id}/reject
        API->>Service: rejectApplication(id, reason)
        Service->>DB: Update status = REJECTED
        Service->>DB: Save rejection reason
        Service->>Notify: Optional rejection notification
        Notify-->>Service: Notification result
        Service-->>API: Rejected Application
        API-->>UI: 200 Rejected
    end
```

## SEQ-06 — Schedule Interview + Check Calendar + Send Invitation

**Main endpoints:** 
- `GET /interviews/availability`
- `POST /interviews`
- `POST /interviews/{interviewId}/participants`
- `POST /interviews/{interviewId}/calendar-sync`
- `POST /interviews/{interviewId}/send-invitation`

```mermaid
sequenceDiagram
    autonumber

    actor HR
    participant UI as Schedule Interview UI
    participant API as Interview API
    participant Service as Interview Service
    participant DB as Database
    participant Integration as Integration Service
    participant Graph as Microsoft Graph
    actor Candidate
    actor Interviewer

    HR->>UI: Select application + interview round
    HR->>UI: Select interviewers

    UI->>API: GET /interviews/availability
    API->>Service: getAvailability(interviewers, date, duration)
    Service->>Integration: Check free/busy
    Integration->>Graph: Get calendar free/busy
    Graph-->>Integration: Availability
    Integration-->>Service: Available slots
    Service-->>API: Available slots
    API-->>UI: 200 Available slots

    HR->>UI: Select date/time/room
    UI->>API: POST /interviews
    API->>Service: createInterview(request)
    Service->>DB: Create Interview
    DB-->>Service: Interview

    loop Each interviewer
        Service->>DB: Create InterviewParticipant
    end

    Service->>Integration: Create calendar event
    Integration->>Graph: Create Outlook event / Teams meeting
    Graph-->>Integration: external_event_id + meeting_url
    Integration->>DB: Save CalendarEvent
    Integration-->>Service: Calendar event

    Service-->>API: Scheduled Interview
    API-->>UI: 201 Interview

    UI->>API: POST /interviews/{id}/send-invitation
    API->>Service: sendInvitation(interviewId)
    Service->>Integration: Send calendar/email invitation
    Integration->>Graph: Send invitations
    Graph-->>Candidate: Interview invitation
    Graph-->>Interviewer: Interview invitation
    Graph-->>Integration: Success
    Integration-->>Service: Sent
    Service-->>API: Invitation sent
    API-->>UI: 200 Sent
```

## SEQ-07 — Interview Evaluation + Decision

**Main endpoints:** 
- `POST /interviews/{interviewId}/evaluations`
- `POST /interviews/{interviewId}/decision`

```mermaid
sequenceDiagram
    autonumber

    actor Interviewer
    actor HRM as HR Manager
    participant UI as Interview UI
    participant API as Interview API
    participant Service as Interview Service
    participant App as Application Service
    participant DB as Database

    Interviewer->>UI: Open completed interview
    Interviewer->>UI: Enter scores + feedback
    UI->>API: POST /interviews/{id}/evaluations
    API->>Service: createEvaluation(request)

    Service->>DB: Validate interviewer participation
    DB-->>Service: Participant

    Service->>Service: Calculate overall score
    Service->>DB: Save InterviewEvaluation
    DB-->>Service: Evaluation
    Service-->>API: Evaluation
    API-->>UI: 201 Evaluation

    HRM->>UI: Review evaluations
    HRM->>UI: Submit hiring decision
    UI->>API: POST /interviews/{id}/decision
    API->>Service: makeDecision(interviewId, decision)

    Service->>DB: Load Interview + Evaluations
    DB-->>Service: Interview + Evaluations

    alt Next Interview Round
        Service->>App: Change application stage to next interview
        App->>DB: Update Application.stage
    else Proceed to Offer
        Service->>App: Change application stage to OFFER
        App->>DB: Update Application.stage
    else Reject
        Service->>App: Reject application
        App->>DB: Update status = REJECTED
    end

    Service-->>API: Decision result
    API-->>UI: 200 Decision
```

## SEQ-08 — Create & Send Offer

**Main endpoints:** 
- `POST /offers`
- `PATCH /offers/{offerId}`
- `POST /offers/{offerId}/send`

```mermaid
sequenceDiagram
    autonumber

    actor HR
    participant UI as Offer UI
    participant API as Offer API
    participant Service as Offer Service
    participant Template as Template Service
    participant DB as Database
    participant Integration as Email Integration
    actor Candidate

    HR->>UI: Open candidate in Offer stage
    HR->>UI: Select offer template
    HR->>UI: Enter salary, dates, employment type, benefits

    UI->>API: POST /offers
    API->>Service: createOffer(request)

    Service->>DB: Load Application
    DB-->>Service: Application + Candidate + Job

    Service->>Template: Load selected template
    Template->>DB: Get Template
    DB-->>Template: Template
    Template-->>Service: Template content

    Service->>Service: Render candidate/job variables
    Service->>DB: Create Offer(status=DRAFT)
    DB-->>Service: Offer
    Service-->>API: Draft Offer
    API-->>UI: 201 Offer preview

    opt HR edits offer
        UI->>API: PATCH /offers/{id}
        API->>Service: updateOffer()
        Service->>DB: Update Offer
        Service-->>API: Updated Offer
        API-->>UI: 200 Offer
    end

    HR->>UI: Send Offer
    UI->>API: POST /offers/{id}/send
    API->>Service: sendOffer(id)
    Service->>Integration: Send rendered offer email
    Integration-->>Candidate: Offer email
    Integration-->>Service: Sent
    Service->>DB: Update status = SENT, sent_at = now
    Service-->>API: Sent Offer
    API-->>UI: 200 Sent
```

## SEQ-09 — Offer Response + Start Onboarding

**Main endpoints:** 
- `POST /offers/{offerId}/accept`
- `POST /offers/{offerId}/decline`
- `POST /onboardings`
- `POST /onboardings/{onboardingId}/send`

```mermaid
sequenceDiagram
    autonumber

    actor Candidate
    actor HR
    participant UI as HR Platform
    participant OfferAPI as Offer API
    participant Offer as Offer Service
    participant Onboarding as Onboarding Service
    participant Template as Template Service
    participant Integration as Email Integration
    participant DB as Database

    alt Candidate accepts offer
        Candidate->>OfferAPI: POST /offers/{id}/accept
        OfferAPI->>Offer: acceptOffer(id)
        Offer->>DB: Update Offer = ACCEPTED
        Offer->>DB: Update Application = HIRED
        Offer-->>OfferAPI: Accepted
        OfferAPI-->>Candidate: 200 Accepted

        HR->>UI: Start onboarding
        HR->>UI: Select onboarding template
        UI->>Onboarding: POST /onboardings

        Onboarding->>Template: Load onboarding template + tasks
        Template->>DB: Get Template + TemplateTasks
        DB-->>Template: Template data
        Template-->>Onboarding: Template + tasks

        Onboarding->>DB: Create Onboarding
        loop Each template task
            Onboarding->>DB: Create OnboardingTask
        end

        DB-->>Onboarding: Onboarding created
        Onboarding-->>UI: 201 Onboarding

        HR->>UI: Send onboarding
        UI->>Onboarding: POST /onboardings/{id}/send
        Onboarding->>Template: Render onboarding content
        Template-->>Onboarding: Rendered content
        Onboarding->>Integration: Send onboarding email
        Integration-->>Candidate: Welcome / onboarding email
        Integration-->>Onboarding: Sent
        Onboarding->>DB: status = IN_PROGRESS, sent_at = now
        Onboarding-->>UI: 200 Sent

    else Candidate declines offer
        Candidate->>OfferAPI: POST /offers/{id}/decline
        OfferAPI->>Offer: declineOffer(id)
        Offer->>DB: Update Offer = DECLINED
        Offer->>DB: Close/reject Application
        Offer-->>OfferAPI: Declined
        OfferAPI-->>Candidate: 200 Declined
    end
```

## SEQ-10 — Connect / Sync External Integration

**Main endpoints:** 
- `POST /integrations`
- `POST /integrations/{integrationId}/test`
- `POST /integrations/{integrationId}/connect`
- `POST /integrations/{integrationId}/sync`

```mermaid
sequenceDiagram
    autonumber

    actor Admin as Admin / HR Manager
    participant UI as Integration UI
    participant API as Integration API
    participant Service as Integration Service
    participant Secret as Secret Storage
    participant DB as Database
    participant Provider as External Provider

    Admin->>UI: Enter integration configuration
    UI->>API: POST /integrations
    API->>Service: createIntegration(config)

    Service->>Secret: Store client secret securely
    Secret-->>Service: Secret reference
    Service->>DB: Save Integration configuration
    DB-->>Service: Integration
    Service-->>API: Integration
    API-->>UI: 201 Integration

    Admin->>UI: Test connection
    UI->>API: POST /integrations/{id}/test
    API->>Service: testConnection(id)
    Service->>DB: Load Integration
    DB-->>Service: Configuration
    Service->>Secret: Read credentials
    Secret-->>Service: Credentials
    Service->>Provider: Test authentication/API access

    alt Connection failed
        Provider-->>Service: Error
        Service-->>API: Test failed
        API-->>UI: Connection error
    else Connection successful
        Provider-->>Service: Success
        Service-->>API: Test successful
        API-->>UI: Connection valid

        Admin->>UI: Connect
        UI->>API: POST /integrations/{id}/connect
        API->>Service: connect(id)
        Service->>Provider: OAuth / authorization
        Provider-->>Service: Access authorization
        Service->>DB: status = CONNECTED
        Service-->>API: Connected
        API-->>UI: 200 Connected

        Admin->>UI: Sync
        UI->>API: POST /integrations/{id}/sync
        API->>Service: sync(id)
        Service->>Provider: Fetch / push external data
        Provider-->>Service: Sync data/result
        Service->>DB: Persist synced data
        Service->>DB: Update last_sync_at
        Service-->>API: Sync result
        API-->>UI: 200 Sync result
    end
```
