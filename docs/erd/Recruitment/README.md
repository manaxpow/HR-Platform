# RECRUITMENT MODULE ERD

## High-Level ERD
This diagram illustrates the core entities and their relationships across the entire module without displaying individual fields.

```mermaid
%%{init: {
  "flowchart": {
    "nodeSpacing": 35,
    "rankSpacing": 70,
    "curve": "basis"
  },
  "themeVariables": {
    "fontSize": "18px"
  }
}}%%

flowchart TB

    %% =====================================================
    %% ORGANIZATION
    %% =====================================================
    subgraph ORG["Organization"]
        direction TB

        ROLE["Role"]
        USER["User Account"]
        DEPT["Department"]
        POS["Position"]
        EMP["Employee"]

        ROLE -->|"1 : N"| USER
        DEPT -->|"1 : N"| POS
        POS -->|"1 : N"| EMP
        DEPT -->|"1 : N"| EMP
        EMP -->|"1 : 0..1"| USER
    end


    %% =====================================================
    %% REQUIREMENT
    %% =====================================================
    subgraph REQ_GROUP["Recruitment Requirement"]
        direction TB

        REQ["Recruitment Requirement"]
    end

    DEPT -->|"1 : N"| REQ
    POS -->|"1 : N"| REQ
    EMP -->|"Hiring Manager<br/>1 : N"| REQ


    %% =====================================================
    %% JOB
    %% =====================================================
    subgraph JOB_GROUP["Job"]
        direction TB

        JOB["Job"]
        JOB_TEAM["Job Hiring Team"]
        JOB_HISTORY["Job Activity History"]

        JOB -->|"1 : N"| JOB_TEAM
        JOB_TEAM --> JOB_HISTORY
    end

    REQ -->|"1 : N"| JOB
    EMP -->|"1 : N"| JOB_TEAM
    EMP -->|"performs"| JOB_HISTORY


    %% =====================================================
    %% JOB PUBLICATION
    %% =====================================================
    subgraph PUBLICATION_GROUP["Job Publication"]
        direction TB

        JOB_PUBLICATION["Job Publication"]
        INTEGRATION["Integration"]

        INTEGRATION -->|"1 : N"| JOB_PUBLICATION
    end

    JOB -->|"1 : N"| JOB_PUBLICATION


    %% =====================================================
    %% APPLICATION
    %% =====================================================
    subgraph APPLICATION_GROUP["Candidate & Application"]
        direction TB

        CANDIDATE["Candidate"]
        APP["Application"]
        SOURCE["Application Source"]
        CV["CV / Resume"]

        CANDIDATE -->|"1 : N"| APP
        SOURCE -->|"1 : N"| APP
        APP -->|"1 : 0..1"| CV
    end

    JOB -->|"1 : N"| APP


    %% =====================================================
    %% INTERVIEW
    %% =====================================================
    subgraph INTERVIEW_GROUP["Interview"]
        direction TB

        INTERVIEW["Interview"]
        PARTICIPANT["Interview Participant"]
        EVALUATION["Interview Evaluation"]
        CALENDAR["Calendar Event"]

        INTERVIEW -->|"1 : N"| PARTICIPANT
        PARTICIPANT --> EVALUATION
        EVALUATION --> CALENDAR
    end

    APP -->|"1 : N"| INTERVIEW

    EMP -->|"1 : N"| PARTICIPANT
    EMP -->|"1 : N"| EVALUATION
    INTEGRATION -->|"1 : N"| CALENDAR


    %% =====================================================
    %% OFFER
    %% =====================================================
    subgraph OFFER_GROUP["Offer"]
        direction TB

        TEMPLATE["Template"]
        OFFER["Offer"]
        TEMPLATE_TASK["Template Task"]

        TEMPLATE -->|"1 : N"| OFFER
        OFFER --> TEMPLATE_TASK
    end

    APP -->|"1 : 0..1"| OFFER


    %% =====================================================
    %% ONBOARDING
    %% =====================================================
    subgraph ONBOARDING_GROUP["Onboarding"]
        direction TB

        ONBOARDING["Onboarding"]
        ONBOARDING_TASK["Onboarding Task"]

        ONBOARDING -->|"1 : N"| ONBOARDING_TASK
    end

    OFFER -->|"1 : 0..1"| ONBOARDING
    TEMPLATE -->|"1 : N"| ONBOARDING


    %% =====================================================
    %% INTEGRATION HISTORY
    %% =====================================================
    SYNC_HISTORY["Integration Sync History"]

    INTEGRATION -->|"1 : N"| SYNC_HISTORY


    %% =====================================================
    %% SIMPLE COLORS
    %% =====================================================
    classDef core fill:#E8F1FF,stroke:#555,color:#111,font-size:18px;
    classDef support fill:#F5F5F5,stroke:#777,color:#111,font-size:18px;
    classDef integration fill:#EAF7EA,stroke:#666,color:#111,font-size:18px;

    class ROLE,USER,DEPT,POS,EMP core;
    class REQ,JOB,APP,INTERVIEW,OFFER,ONBOARDING core;

    class CANDIDATE,SOURCE,CV,JOB_TEAM,JOB_HISTORY,PARTICIPANT,EVALUATION,TEMPLATE,TEMPLATE_TASK,ONBOARDING_TASK support;

    class INTEGRATION,JOB_PUBLICATION,CALENDAR,SYNC_HISTORY integration;
```

## Screens

### Auth Screens

#### Login
![Login](../../../images/screen/auth/01.%20Login%20-%20Workforce%20HR.png)

```mermaid
erDiagram
    ROLE ||--o{ USER_ACCOUNT : assigned_to
    EMPLOYEE ||--o| USER_ACCOUNT : has

    USER_ACCOUNT {
        uuid id PK
        string email
        string password_hash
        string auth_provider
        datetime last_login_at
    }
    ROLE {
        uuid id PK
        string name
    }
    EMPLOYEE {
        uuid id PK
        string first_name
        string last_name
    }
```

### Main Screens

#### Recruitment Management
![Recruitment Management](../../../images/screen/recruitment/main/Recruitment%20Management.png)

```mermaid
erDiagram
    RECRUITMENT_REQUIREMENT ||--o{ JOB : creates
    JOB ||--o{ APPLICATION : receives
    APPLICATION ||--o{ INTERVIEW : has
    APPLICATION ||--o| OFFER : receives
    OFFER ||--o| ONBOARDING : starts
    
    RECRUITMENT_REQUIREMENT {
        uuid id PK
    }
    JOB {
        uuid id PK
        uuid requirement_id FK
        string title
        string status
    }
    APPLICATION {
        uuid id PK
        uuid job_id FK
        string stage
        string status
    }
    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string status
    }
    OFFER {
        uuid id PK
        uuid application_id FK
        string status
    }
    ONBOARDING {
        uuid id PK
        uuid offer_id FK
        string status
    }
```

#### Job Management
![Job Management](../../../images/screen/recruitment/main/Job%20Management.png)

```mermaid
erDiagram
    RECRUITMENT_REQUIREMENT ||--o{ JOB : creates
    JOB ||--o{ APPLICATION : receives
    APPLICATION ||--o{ INTERVIEW : has
    APPLICATION ||--o| OFFER : receives
    OFFER ||--o| ONBOARDING : starts
    
    JOB {
        uuid id PK
        uuid requirement_id FK
        uuid department_id FK
        uuid position_id FK
        uuid hiring_manager_id FK
        string title
        text description
        string location
        string employment_type
        string work_mode
        string experience_level
        text benefits
        string status
    }
    RECRUITMENT_REQUIREMENT {
        uuid id PK
        string title
    }
```

#### Application Management
![Application Management](../../../images/screen/recruitment/main/Application%20Management.png)

```mermaid
erDiagram
    CANDIDATE ||--o{ APPLICATION : submits
    JOB ||--o{ APPLICATION : receives
    APPLICATION_SOURCE ||--o{ APPLICATION : source
    APPLICATION ||--|| CV : has
    
    APPLICATION {
        uuid id PK
        uuid job_id FK
        uuid source_id FK
        string stage
        decimal ai_score
        text hr_notes
        text ai_processing_result
        string status
    }
    JOB {
        uuid id PK
        string title
    }
    CANDIDATE {
        uuid id PK
        string first_name
        string last_name
    }
```

#### Requirement Management
![Requirement Management](../../../images/screen/recruitment/main/Requirement%20Management.png)

```mermaid
erDiagram
    DEPARTMENT ||--o{ RECRUITMENT_REQUIREMENT : requests
    POSITION ||--o{ RECRUITMENT_REQUIREMENT : for
    EMPLOYEE ||--o{ RECRUITMENT_REQUIREMENT : manages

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
```

#### Offer Management
![Offer Management](../../../images/screen/recruitment/main/Offer%20Management.png)

```mermaid
erDiagram
    APPLICATION ||--o| OFFER : receives
    TEMPLATE ||--o{ OFFER : used_for

    OFFER {
        uuid id PK
        uuid application_id FK
        uuid template_id FK
        uuid recruiter_id FK
        decimal salary
        string currency
        string employment_type
        date start_date
        date expiry_date
        text benefits_notes
        string email_subject
        text email_body
        string status
        datetime sent_at
    }
    APPLICATION {
        uuid id PK
        string status
    }
    TEMPLATE {
        uuid id PK
        string name
        string type
    }
```

#### Onboarding Management
![Onboarding Management](../../../images/screen/recruitment/main/Onboarding%20Management.png)

```mermaid
erDiagram
    OFFER ||--o| ONBOARDING : starts
    ONBOARDING ||--o{ ONBOARDING_TASK : contains
    TEMPLATE ||--o{ ONBOARDING : used_for

    ONBOARDING {
        uuid id PK
        uuid offer_id FK
        uuid template_id FK
        date start_date
        string status
        datetime sent_at
    }
    OFFER {
        uuid id PK
        string status
    }
    ONBOARDING_TASK {
        uuid id PK
        uuid onboarding_id FK
        string title
        boolean is_required
        string status
    }
    TEMPLATE {
        uuid id PK
        string name
    }
```

#### Schedule Management
![Schedule Management](../../../images/screen/recruitment/main/Schedule%20Management.png)

```mermaid
erDiagram
    APPLICATION ||--o{ INTERVIEW : has
    INTERVIEW ||--o{ INTERVIEW_PARTICIPANT : includes
    EMPLOYEE ||--o{ INTERVIEW_PARTICIPANT : participates
    INTEGRATION ||--o{ CALENDAR_EVENT : syncs
    INTERVIEW ||--o| CALENDAR_EVENT : synced_to

    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string round
        date interview_date
        time start_time
        int duration_minutes
        string room
        string meeting_link
        string meeting_type
        string status
    }
    APPLICATION {
        uuid id PK
        string stage
    }
    INTERVIEW_PARTICIPANT {
        uuid id PK
        uuid interview_id FK
        uuid employee_id FK
        string participant_role
        string status
    }
    CALENDAR_EVENT {
        uuid id PK
        uuid integration_id FK
        string external_event_id
        string sync_status
    }
```

#### Process Interview
![Process Interview](../../../images/screen/recruitment/main/Process%20Interview.png)

```mermaid
erDiagram
    APPLICATION ||--o{ INTERVIEW : has
    INTERVIEW ||--o{ INTERVIEW_EVALUATION : has
    EMPLOYEE ||--o{ INTERVIEW_EVALUATION : evaluates

    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string round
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
```

#### Template Management
![Template Management](../../../images/screen/recruitment/main/Template%20Management.png)

```mermaid
erDiagram
    TEMPLATE ||--o{ TEMPLATE_TASK : contains

    TEMPLATE {
        uuid id PK
        string name
        string type
        string description
        string email_subject
        string status
    }
    TEMPLATE_TASK {
        uuid id PK
        uuid template_id FK
        string title
        int display_order
        boolean is_required
        boolean is_active
    }
```

#### Integration
![Integration](../../../images/screen/recruitment/main/Integation.png)

```mermaid
erDiagram
    INTEGRATION ||--o{ JOB_PUBLICATION : publishes
    INTEGRATION ||--o{ CALENDAR_EVENT : syncs
    INTEGRATION ||--o{ INTEGRATION_SYNC_HISTORY : tracks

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
    }
    JOB_PUBLICATION {
        uuid id PK
        uuid integration_id FK
        string status
    }
    CALENDAR_EVENT {
        uuid id PK
        uuid integration_id FK
        string sync_status
    }
    INTEGRATION_SYNC_HISTORY {
        uuid id PK
        uuid integration_id FK
        string sync_type
        string status
        datetime created_at
    }
```

#### Integration Detail
![Integration Detail](../../../images/screen/recruitment/main/Integration%20Detail.png)

```mermaid
erDiagram
    INTEGRATION ||--o{ JOB_PUBLICATION : publishes
    INTEGRATION ||--o{ CALENDAR_EVENT : syncs
    INTEGRATION ||--o{ INTEGRATION_SYNC_HISTORY : tracks

    INTEGRATION {
        uuid id PK
        string name
        string provider
        string type
        string account_workspace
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
    }
    JOB_PUBLICATION {
        uuid id PK
        uuid integration_id FK
        string status
    }
    CALENDAR_EVENT {
        uuid id PK
        uuid integration_id FK
        string sync_status
    }
    INTEGRATION_SYNC_HISTORY {
        uuid id PK
        uuid integration_id FK
        string sync_type
        string status
        datetime created_at
    }
```


### Sub Screens / Details / Actions

#### Job Detail
![Job Detail](../../../images/screen/recruitment/Job%20Detail.png)

```mermaid
erDiagram
    RECRUITMENT_REQUIREMENT ||--o{ JOB : creates
    JOB ||--o{ JOB_PUBLICATION : published_as
    INTEGRATION ||--o{ JOB_PUBLICATION : publishes
    DEPARTMENT ||--o{ JOB : belongs_to
    POSITION ||--o{ JOB : hires_for
    EMPLOYEE ||--o{ JOB : hiring_manager
    JOB ||--o{ JOB_ACTIVITY_HISTORY : logs
    JOB ||--o{ JOB_HIRING_TEAM : includes

    JOB {
        uuid id PK
        uuid requirement_id FK
        uuid department_id FK
        uuid position_id FK
        uuid hiring_manager_id FK
        string title
        text description
        string location
        string employment_type
        string work_mode
        string experience_level
        text benefits
        string status
    }
    RECRUITMENT_REQUIREMENT {
        uuid id PK
        string title
    }
    JOB_PUBLICATION {
        uuid id PK
        uuid job_id FK
        uuid integration_id FK
        string external_job_id
        string external_url
        string status
    }
    JOB_ACTIVITY_HISTORY {
        uuid id PK
        uuid job_id FK
        string action
        text details
    }
    JOB_HIRING_TEAM {
        uuid id PK
        uuid job_id FK
        string role
    }
```

#### Add Application
![Add Application](../../../images/screen/recruitment/Add%20Appliation.png)

```mermaid
erDiagram
    CANDIDATE ||--o{ APPLICATION : submits
    JOB ||--o{ APPLICATION : receives
    APPLICATION_SOURCE ||--o{ APPLICATION : source
    APPLICATION ||--|| CV : has

    APPLICATION {
        uuid id PK
        uuid job_id FK
        uuid source_id FK
        string stage
        decimal ai_score
        text hr_notes
        text ai_processing_result
        string status
    }
    CANDIDATE {
        uuid id PK
        string first_name
        string last_name
        string email
        string phone
    }
    CV {
        uuid id PK
        uuid application_id FK
        string file_name
        string file_url
    }
    APPLICATION_SOURCE {
        uuid id PK
        string name
    }
```

#### Add Requirement
![Add Requirement](../../../images/screen/recruitment/Add%20Requirement%20(1).png)

```mermaid
erDiagram
    DEPARTMENT ||--o{ RECRUITMENT_REQUIREMENT : requests
    POSITION ||--o{ RECRUITMENT_REQUIREMENT : for
    EMPLOYEE ||--o{ RECRUITMENT_REQUIREMENT : manages

    RECRUITMENT_REQUIREMENT {
        uuid id PK
        uuid department_id FK
        uuid position_id FK
        uuid hiring_manager_id FK
        string title
        int hiring_quantity
        string priority
        string employment_type
        string work_location
        date expected_start_date
        date target_close_date
        string reason_for_hiring
        text description
        decimal salary_min
        decimal salary_max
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
```

#### Add Schedule
![Add Schedule](../../../images/screen/recruitment/Add%20Schedule%20(1).png)

```mermaid
erDiagram
    APPLICATION ||--o{ INTERVIEW : has
    INTERVIEW ||--o{ INTERVIEW_PARTICIPANT : includes
    EMPLOYEE ||--o{ INTERVIEW_PARTICIPANT : participates

    INTERVIEW {
        uuid id PK
        uuid application_id FK
        string round
        date interview_date
        time start_time
        int duration_minutes
        string room
        string meeting_link
        string meeting_type
        text invitation_metadata
    }
    APPLICATION {
        uuid id PK
        string stage
    }
    INTERVIEW_PARTICIPANT {
        uuid id PK
        uuid interview_id FK
        uuid employee_id FK
        string participant_role
    }
    EMPLOYEE {
        uuid id PK
        string first_name
        string last_name
    }
```

#### Add Template
![Add Template](../../../images/screen/recruitment/Add%20Template%20(1).png)

```mermaid
erDiagram
    TEMPLATE ||--o{ TEMPLATE_TASK : contains

    TEMPLATE {
        uuid id PK
        string name
        string type
        string description
        string email_subject
        text content
        text variable_definitions
        string status
    }
    TEMPLATE_TASK {
        uuid id PK
        uuid template_id FK
        string title
        text description
        int display_order
        boolean is_required
    }
```

#### Config Integration
![Config Integration](../../../images/screen/recruitment/Config%20Integration%20(1).png)

```mermaid
erDiagram
    INTEGRATION {
        uuid id PK
        string name
        string provider
        string type
        string account_workspace
        string environment
        string api_version
        string description
        string client_id
        string encrypted_client_secret
        string callback_url
        string sync_mode
        int sync_frequency_minutes
        string data_access
        text health_info
        text rate_limit_info
        text last_error_info
        string status
    }
```

#### Send Offer
![Send Offer](../../../images/screen/recruitment/Send%20Offer%20(1).png)

```mermaid
erDiagram
    APPLICATION ||--o| OFFER : receives
    TEMPLATE ||--o{ OFFER : used_for

    OFFER {
        uuid id PK
        uuid application_id FK
        uuid template_id FK
        uuid recruiter_id FK
        decimal salary
        string currency
        string employment_type
        date start_date
        date expiry_date
        text benefits_notes
        string email_subject
        text email_body
    }
    APPLICATION {
        uuid id PK
        string stage
    }
    TEMPLATE {
        uuid id PK
        text content
    }
```

#### Send Onboarding
![Send Onboarding](../../../images/screen/recruitment/Send%20Onboarding%20(1).png)

```mermaid
erDiagram
    OFFER ||--o| ONBOARDING : starts
    ONBOARDING ||--o{ ONBOARDING_TASK : contains
    TEMPLATE ||--o{ ONBOARDING : used_for

    ONBOARDING {
        uuid id PK
        uuid offer_id FK
        uuid template_id FK
        date start_date
        string email_subject
        text email_body
    }
    OFFER {
        uuid id PK
        string status
    }
    TEMPLATE {
        uuid id PK
        text content
    }
    ONBOARDING_TASK {
        uuid id PK
        uuid onboarding_id FK
        string title
        boolean is_required
    }
```
