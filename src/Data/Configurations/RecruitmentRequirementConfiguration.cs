using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RecruitmentRequirementConfiguration : IEntityTypeConfiguration<RecruitmentRequirement>
{
    public void Configure(EntityTypeBuilder<RecruitmentRequirement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Position).WithMany().HasForeignKey(x => x.PositionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.HiringManager).WithMany().HasForeignKey(x => x.HiringManagerId).OnDelete(DeleteBehavior.Restrict);
    }
}
