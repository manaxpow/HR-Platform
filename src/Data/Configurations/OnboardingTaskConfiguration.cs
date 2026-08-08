using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OnboardingTaskConfiguration : IEntityTypeConfiguration<OnboardingTask>
{
    public void Configure(EntityTypeBuilder<OnboardingTask> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne<Onboarding>().WithMany().HasForeignKey(x => x.OnboardingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TemplateTask>().WithMany().HasForeignKey(x => x.TemplateTaskId).OnDelete(DeleteBehavior.Restrict);
    }
}
