using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class InterviewEvaluation
{
    [Key]
    public Guid Id { get; set; }

    public Guid InterviewId { get; set; }

    public Interview Interview { get; set; } = null!;

    public Guid EvaluatorId { get; set; }

    public Employee Evaluator { get; set; } = null!;

    public decimal TechnicalScore { get; set; }

    public decimal CommunicationScore { get; set; }

    public decimal ProblemSolvingScore { get; set; }

    public decimal CultureFitScore { get; set; }

    public decimal OverallScore { get; set; }

    public string Strengths { get; set; } = string.Empty;

    public string Concerns { get; set; } = string.Empty;

    public string Feedback { get; set; } = string.Empty;

    public string Recommendation { get; set; } = string.Empty;

    public DateTime EvaluatedAt { get; set; }
}
