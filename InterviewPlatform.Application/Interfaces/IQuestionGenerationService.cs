using InterviewPlatform.Application.DTOs;

namespace InterviewPlatform.Application.Interfaces;

public interface IQuestionGenerationService
{
    Task<List<QuestionDto>> GenerateHRQuestionsAsync();
    Task<List<QuestionDto>> GenerateTechnicalQuestionsAsync(List<string> skills);
    Task<List<QuestionDto>> GenerateInterviewQuestionsAsync(int resumeId);
    Task<List<QuestionDto>> GenerateInterviewQuestionsWithJobDescriptionAsync(int resumeId, JobDescriptionDto jobDescription);
}
