using System;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Auth
    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    // Organization
    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Position> Positions => Set<Position>();

    public DbSet<Employee> Employees => Set<Employee>();

    // Requirement & Job
    public DbSet<RecruitmentRequirement> RecruitmentRequirements => Set<RecruitmentRequirement>();

    public DbSet<Job> Jobs => Set<Job>();

    // Application & Candidate
    public DbSet<Candidate> Candidates => Set<Candidate>();

    public DbSet<Application> Applications => Set<Application>();

    public DbSet<Cv> Cvs => Set<Cv>();

    public DbSet<ApplicationSource> ApplicationSources => Set<ApplicationSource>();

    // Interview
    public DbSet<Interview> Interviews => Set<Interview>();

    public DbSet<InterviewParticipant> InterviewParticipants => Set<InterviewParticipant>();

    public DbSet<InterviewEvaluation> InterviewEvaluations => Set<InterviewEvaluation>();

    // Offer & Onboarding
    public DbSet<Offer> Offers => Set<Offer>();

    public DbSet<Onboarding> Onboardings => Set<Onboarding>();

    public DbSet<OnboardingTask> OnboardingTasks => Set<OnboardingTask>();

    // Template
    public DbSet<Template> Templates => Set<Template>();

    public DbSet<TemplateTask> TemplateTasks => Set<TemplateTask>();

    // Integration
    public DbSet<Integration> Integrations => Set<Integration>();

    public DbSet<JobPublication> JobPublications => Set<JobPublication>();

    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.SeedData();
    }
}
