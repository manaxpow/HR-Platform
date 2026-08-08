using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class JobPublicationConfiguration : IEntityTypeConfiguration<JobPublication>
{
    public void Configure(EntityTypeBuilder<JobPublication> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne<Job>().WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Integration>().WithMany().HasForeignKey(x => x.IntegrationId).OnDelete(DeleteBehavior.Restrict);
    }
}
