# RECRUITMENT MODULE ERD

```mermaid
flowchart TB

    %% =====================================================
    %% AUTHENTICATION & ORGANIZATION
    %% =====================================================
    Role["Role"]
    UserAccount["User Account"]
    Employee["Employee"]
    Department["Department"]

    Role -->|"1 : N"| UserAccount
    Employee -->|"1 : 0..1"| UserAccount
    Department -->|"1 : N"| Employee


    %% =====================================================
    %% REQUIREMENT & JOB
    %% =====================================================
    Requirement["Recruitment Requirement"]
    Job["Job"]

    Department -->|"1 : N"| Requirement
    Employee -->|"1 : N<br/>Hiring Manager"| Requirement

    Requirement -->|"1 : N"| Job


    %% =====================================================
    %% JOB PUBLICATION
    %% =====================================================
    Integration["Integration"]
    JobPublication["Job Publication"]

    Job -->|"1 : N"| JobPublication
    Integration -->|"1 : N"| JobPublication


    %% =====================================================
    %% CANDIDATE & APPLICATION
    %% =====================================================
    Candidate["Candidate"]
    Application["Application"]
    CV["CV / Resume"]
    ApplicationSource["Application Source"]

    Candidate -->|"1 : N"| Application
    Job -->|"1 : N"| Application

    ApplicationSource -->|"1 : N"| Application

    Application -->|"1 : 1"| CV

    Employee -->|"1 : N<br/>Owner"| Application


    %% =====================================================
    %% INTERVIEW
    %% =====================================================
    Interview["Interview"]
    InterviewParticipant["Interview Participant"]
    InterviewEvaluation["Interview Evaluation"]

    Application -->|"1 : N"| Interview

    Interview -->|"1 : N"| InterviewParticipant
    Employee -->|"1 : N"| InterviewParticipant

    Interview -->|"1 : N"| InterviewEvaluation
    Employee -->|"1 : N"| InterviewEvaluation


    %% =====================================================
    %% OFFER
    %% =====================================================
    Offer["Offer"]

    Application -->|"1 : 0..1"| Offer


    %% =====================================================
    %% ONBOARDING
    %% =====================================================
    Onboarding["Onboarding"]
    OnboardingTask["Onboarding Task"]

    Offer -->|"1 : 0..1"| Onboarding
    Onboarding -->|"1 : N"| OnboardingTask


    %% =====================================================
    %% TEMPLATE
    %% =====================================================
    Template["Template"]

    Template -->|"1 : N"| Job
    Template -->|"1 : N"| Offer
    Template -->|"1 : N"| Onboarding


    %% =====================================================
    %% APPLICATION SOURCE CONNECTION
    %% =====================================================
    JobPublication -.->|"source"| ApplicationSource
    Integration -.->|"Email / Job Platform"| ApplicationSource
```

## Authentication & Organization ERD

```mermaid
erDiagram

    ROLE ||--o{ USER_ACCOUNT : assigned_to

    EMPLOYEE ||--o| USER_ACCOUNT : has

    DEPARTMENT ||--o{ POSITION : contains
    DEPARTMENT ||--o{ EMPLOYEE : has

    POSITION ||--o{ EMPLOYEE : assigned_to

    EMPLOYEE ||--o| DEPARTMENT : manages


    ROLE {
        uuid id PK
        string name
        string description
        boolean is_active
        datetime created_at
        datetime updated_at
    }

    USER_ACCOUNT {
        uuid id PK
        uuid employee_id FK
        uuid role_id FK
        string username
        string email
        string password_hash
        string auth_provider
        string provider_user_id
        boolean is_active
        datetime last_login_at
        datetime created_at
        datetime updated_at
    }

    DEPARTMENT {
        uuid id PK
        uuid manager_id FK
        string name
        string code
        string description
        boolean is_active
        datetime created_at
        datetime updated_at
    }

    POSITION {
        uuid id PK
        uuid department_id FK
        string title
        string code
        string description
        boolean is_active
        datetime created_at
        datetime updated_at
    }

    EMPLOYEE {
        uuid id PK
        uuid department_id FK
        uuid position_id FK
        string employee_code
        string first_name
        string last_name
        string work_email
        string phone
        date hire_date
        string employment_type
        string status
        datetime created_at
        datetime updated_at
    }
```

## Recruitment Process ERD

```mermaid
erDiagram

    %% =========================
    %% CANDIDATE / APPLICATION
    %% =========================

    CANDIDATE ||--o{ APPLICATION : submits
    JOB ||--o{ APPLICATION : receives
    APPLICATION_SOURCE ||--o{ APPLICATION : provides
    EMPLOYEE ||--o{ APPLICATION : owns
    APPLICATION ||--|| CV : has

    CANDIDATE {
        uuid id PK
        string first_name
        string last_name
        string email
        string phone
        string current_position
        string status
        datetime created_at
        datetime updated_at
    }

    APPLICATION {
        uuid id PK
        uuid candidate_id FK
        uuid job_id FK
        uuid source_id FK
        uuid owner_id FK
        string stage
        decimal ai_score
        string status
        datetime applied_at
        datetime created_at
        datetime updated_at
    }

    CV {
        uuid id PK
        uuid application_id FK
        string file_name
        string file_url
        text parsed_content
        datetime uploaded_at
    }

    APPLICATION_SOURCE {
        uuid id PK
        string name
        string type
        string external_source
        boolean is_active
        datetime created_at
    }


    %% =========================
    %% INTERVIEW
    %% =========================

    APPLICATION ||--o{ INTERVIEW : has

    INTERVIEW ||--o{ INTERVIEW_PARTICIPANT : includes
    EMPLOYEE ||--o{ INTERVIEW_PARTICIPANT : participates

    INTERVIEW ||--o{ INTERVIEW_EVALUATION : has
    EMPLOYEE ||--o{ INTERVIEW_EVALUATION : evaluates

    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string round
        datetime start_time
        datetime end_time
        string location
        string meeting_url
        string external_event_id
        string status
        text notes
        datetime created_at
        datetime updated_at
    }

    INTERVIEW_PARTICIPANT {
        uuid id PK
        uuid interview_id FK
        uuid employee_id FK
        string role
        string response_status
    }

    INTERVIEW_EVALUATION {
        uuid id PK
        uuid interview_id FK
        uuid evaluator_id FK
        decimal technical_score
        decimal communication_score
        decimal problem_solving_score
        decimal culture_fit_score
        decimal overall_score
        string recommendation
        text feedback
        datetime evaluated_at
    }


    %% =========================
    %% OFFER
    %% =========================

    APPLICATION ||--o| OFFER : receives
    EMPLOYEE ||--o{ OFFER : creates

    OFFER {
        uuid id PK
        uuid application_id FK
        uuid created_by FK
        decimal salary
        string currency
        date start_date
        date expiry_date
        string employment_type
        string status
        datetime sent_at
        datetime responded_at
        datetime created_at
        datetime updated_at
    }


    %% =========================
    %% ONBOARDING
    %% =========================

    OFFER ||--o| ONBOARDING : starts
    ONBOARDING ||--o{ ONBOARDING_TASK : contains
    EMPLOYEE ||--o{ ONBOARDING_TASK : assigned

    ONBOARDING {
        uuid id PK
        uuid offer_id FK
        date start_date
        date expected_completion_date
        string status
        datetime created_at
        datetime updated_at
    }

    ONBOARDING_TASK {
        uuid id PK
        uuid onboarding_id FK
        uuid assigned_to FK
        string title
        text description
        date due_date
        string status
        datetime completed_at
    }
```

## Template & Integration ERD

```mermaid
erDiagram

    %% =========================
    %% TEMPLATE
    %% =========================

    EMPLOYEE ||--o{ TEMPLATE : creates

    TEMPLATE {
        uuid id PK
        uuid created_by FK
        string name
        string type
        string subject
        text content
        string status
        datetime created_at
        datetime updated_at
    }


    %% =========================
    %% INTEGRATION
    %% =========================

    INTEGRATION ||--o{ JOB_PUBLICATION : publishes
    JOB ||--o{ JOB_PUBLICATION : has

    INTEGRATION ||--o{ CALENDAR_EVENT : syncs
    INTERVIEW ||--o| CALENDAR_EVENT : has

    INTEGRATION {
        uuid id PK
        string name
        string provider
        string type
        string status
        datetime connected_at
        datetime last_sync_at
        datetime created_at
        datetime updated_at
    }

    JOB_PUBLICATION {
        uuid id PK
        uuid job_id FK
        uuid integration_id FK
        string external_job_id
        string external_url
        string status
        datetime published_at
        datetime closed_at
    }

    CALENDAR_EVENT {
        uuid id PK
        uuid interview_id FK
        uuid integration_id FK
        string external_event_id
        string meeting_url
        string status
        datetime synced_at
        datetime created_at
        datetime updated_at
    }
```
