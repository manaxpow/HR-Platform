using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class InterviewEvaluationConfiguration : IEntityTypeConfiguration<InterviewEvaluation>
{
    public void Configure(EntityTypeBuilder<InterviewEvaluation> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Interview).WithMany(x => x.Evaluations).HasForeignKey(x => x.InterviewId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Evaluator).WithMany().HasForeignKey(x => x.EvaluatorId).OnDelete(DeleteBehavior.Restrict);
    }
}
