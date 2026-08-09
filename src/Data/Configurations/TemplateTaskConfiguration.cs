using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TemplateTaskConfiguration : IEntityTypeConfiguration<TemplateTask>
{
    public void Configure(EntityTypeBuilder<TemplateTask> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Template).WithMany(x => x.Tasks).HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Restrict);
    }
}
