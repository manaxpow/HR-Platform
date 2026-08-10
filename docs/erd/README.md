# FULL RECRUITMENT MODULE ERD

This document contains the complete database schema for the Recruitment module, organized into logical groups.

### 1. Organization & Recruitment Requirement ERD

```mermaid
erDiagram
    ROLE ||--o{ USER_ACCOUNT : assigned_to
    EMPLOYEE ||--o| USER_ACCOUNT : has

    DEPARTMENT ||--o{ POSITION : contains
    DEPARTMENT ||--o{ EMPLOYEE : has
    POSITION ||--o{ EMPLOYEE : assigned_to

    DEPARTMENT ||--o{ RECRUITMENT_REQUIREMENT : requests
    POSITION ||--o{ RECRUITMENT_REQUIREMENT : for
    EMPLOYEE ||--o{ RECRUITMENT_REQUIREMENT : manages

    RECRUITMENT_REQUIREMENT ||--o{ JOB : creates

    ROLE {
        uuid id PK
        string name
    }

    USER_ACCOUNT {
        uuid id PK
        uuid role_id FK
        uuid employee_id FK
        string email
        string password_hash
        string auth_provider
        datetime last_login_at
    }

    DEPARTMENT {
        uuid id PK
        string name
    }

    POSITION {
        uuid id PK
        string title
    }

    EMPLOYEE {
        uuid id PK
        uuid department_id FK
        uuid position_id FK
        string first_name
        string last_name
    }

    RECRUITMENT_REQUIREMENT {
        uuid id PK
        uuid department_id FK
        uuid position_id FK
        uuid hiring_manager_id FK
        string title
        int hiring_quantity
        string priority
        string employment_type
        string status
        string work_location
        date expected_start_date
        date target_close_date
        string reason_for_hiring
        text description
        decimal salary_min
        decimal salary_max
    }

    JOB {
        uuid id PK
        uuid requirement_id FK
        string title
        string status
    }
```

### 2. Job & Application ERD

#### 2.1 Job ERD

```mermaid
erDiagram
    RECRUITMENT_REQUIREMENT ||--o{ JOB : creates

    DEPARTMENT ||--o{ JOB : belongs_to
    POSITION ||--o{ JOB : hires_for
    EMPLOYEE ||--o{ JOB : hiring_manager

    JOB ||--o{ JOB_HIRING_TEAM : includes
    EMPLOYEE ||--o{ JOB_HIRING_TEAM : participates

    JOB ||--o{ JOB_ACTIVITY_HISTORY : logs
    EMPLOYEE ||--o{ JOB_ACTIVITY_HISTORY : performs

    RECRUITMENT_REQUIREMENT {
        uuid id PK
        string title
    }

    JOB {
        uuid id PK
        uuid requirement_id FK
        uuid department_id FK
        uuid position_id FK
        uuid hiring_manager_id FK
        string title
        string status
        text description
        string location
        string employment_type
        string work_mode
        string experience_level
        text benefits
    }

    DEPARTMENT {
        uuid id PK
        string name
    }

    POSITION {
        uuid id PK
        string title
    }

    EMPLOYEE {
        uuid id PK
        string first_name
        string last_name
    }

    JOB_HIRING_TEAM {
        uuid id PK
        uuid job_id FK
        uuid employee_id FK
        string role
    }

    JOB_ACTIVITY_HISTORY {
        uuid id PK
        uuid job_id FK
        uuid performed_by_id FK
        string action
        text details
        datetime created_at
    }
```

#### 2.2 Application ERD

```mermaid
erDiagram
    JOB ||--o{ APPLICATION : receives

    CANDIDATE ||--o{ APPLICATION : submits
    APPLICATION_SOURCE ||--o{ APPLICATION : source
    EMPLOYEE ||--o{ APPLICATION : owns

    APPLICATION ||--o| CV : has

    JOB {
        uuid id PK
        string title
    }

    EMPLOYEE {
        uuid id PK
        string first_name
        string last_name
    }

    CANDIDATE {
        uuid id PK
        string first_name
        string last_name
        string email
        string phone
    }

    APPLICATION_SOURCE {
        uuid id PK
        string name
    }

    APPLICATION {
        uuid id PK
        uuid candidate_id FK
        uuid job_id FK
        uuid source_id FK
        uuid owner_id FK
        string stage
        string status
        decimal ai_score
        text hr_notes
        text ai_processing_result
    }

    CV {
        uuid id PK
        uuid application_id FK
        string file_name
        string file_url
    }
```

### 3. Offer & Onboarding ERD

```mermaid
erDiagram
    APPLICATION ||--o{ INTERVIEW : has

    INTERVIEW ||--o{ INTERVIEW_PARTICIPANT : includes
    EMPLOYEE ||--o{ INTERVIEW_PARTICIPANT : participates

    INTERVIEW ||--o{ INTERVIEW_EVALUATION : has
    EMPLOYEE ||--o{ INTERVIEW_EVALUATION : evaluates

    APPLICATION ||--o| OFFER : receives
    EMPLOYEE ||--o{ OFFER : creates

    TEMPLATE ||--o{ OFFER : used_for

    OFFER ||--o| ONBOARDING : starts

    TEMPLATE ||--o{ ONBOARDING : used_for
    ONBOARDING ||--o{ ONBOARDING_TASK : contains

    APPLICATION {
        uuid id PK
        uuid candidate_id FK
        uuid job_id FK
        string stage
        string status
    }

    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string status
        string round
        date interview_date
        time start_time
        int duration_minutes
        string room
        string meeting_link
        string meeting_type
        text invitation_metadata
    }

    INTERVIEW_PARTICIPANT {
        uuid id PK
        uuid interview_id FK
        uuid employee_id FK
        string participant_role
        string status
    }

    INTERVIEW_EVALUATION {
        uuid id PK
        uuid interview_id FK
        uuid evaluator_id FK
        int score
        text comments
        string recommendation
    }

    EMPLOYEE {
        uuid id PK
        string first_name
        string last_name
    }

    OFFER {
        uuid id PK
        uuid application_id FK
        uuid template_id FK
        uuid recruiter_id FK
        string status
        decimal salary
        string currency
        string employment_type
        date start_date
        date expiry_date
        text benefits_notes
        string email_subject
        text email_body
        datetime sent_at
    }

    TEMPLATE {
        uuid id PK
        string name
        string type
    }

    ONBOARDING {
        uuid id PK
        uuid offer_id FK
        uuid template_id FK
        string status
        date start_date
        datetime sent_at
        string email_subject
        text email_body
    }

    ONBOARDING_TASK {
        uuid id PK
        uuid onboarding_id FK
        string title
        boolean is_required
        string status
    }
```

### 4. Integration & Additional ERD

#### 4.1 Integration ERD

```mermaid
%%{init: {'er': {'layoutDirection': 'LR'}}}%%
erDiagram
    JOB ||--o{ JOB_PUBLICATION : published_as
    INTEGRATION ||--o{ JOB_PUBLICATION : publishes

    INTERVIEW ||--o| CALENDAR_EVENT : synced_to
    INTEGRATION ||--o{ CALENDAR_EVENT : syncs

    INTEGRATION ||--o{ INTEGRATION_SYNC_HISTORY : logs

    JOB {
        uuid id PK
        string title
        string status
    }

    JOB_PUBLICATION {
        uuid id PK
        uuid integration_id FK
        uuid job_id FK
        string status
        string external_job_id
        string external_url
    }

    INTERVIEW {
        uuid id PK
        string round
        string status
    }

    CALENDAR_EVENT {
        uuid id PK
        uuid interview_id FK
        uuid integration_id FK
        string external_event_id
        string sync_status
    }

    INTEGRATION {
        uuid id PK
        string name
        string provider
        string type
        string environment
        string api_version
        string description
        string client_id
        string encrypted_client_secret
        string sync_mode
        int sync_frequency_minutes
        string data_access
        text health_info
        text rate_limit_info
        text last_error_info
        string status
        string account_workspace
        string callback_url
    }

    INTEGRATION_SYNC_HISTORY {
        uuid id PK
        uuid integration_id FK
        string sync_type
        string status
        datetime created_at
    }
```

#### 4.2 Template ERD

```mermaid
%%{init: {'er': {'layoutDirection': 'LR'}}}%%
erDiagram
    TEMPLATE ||--o{ TEMPLATE_TASK : contains
    TEMPLATE ||--o{ OFFER : used_for
    TEMPLATE ||--o{ ONBOARDING : used_for

    TEMPLATE {
        uuid id PK
        string name
        string type
        string description
        string email_subject
        string status
        text content
        text variable_definitions
    }

    TEMPLATE_TASK {
        uuid id PK
        uuid template_id FK
        string title
        int display_order
        boolean is_required
        boolean is_active
        text description
    }

    OFFER {
        uuid id PK
        uuid template_id FK
    }

    ONBOARDING {
        uuid id PK
        uuid template_id FK
    }
```
