using InterviewPlatform.Application.DTOs;

namespace InterviewPlatform.Application.Interfaces;

public interface IEvaluationService
{
    Task<InterviewReportDto> EvaluateInterviewAsync(List<InterviewAnswerDto> answers);
    Task<AnswerEvaluationDto> EvaluateAnswerAsync(QuestionDto question, string answer);
    Task<InterviewReportDto> GenerateReportAsync(int sessionId);
}
