using AutoMapper;
using Interview.Application.Questions.Dto;
using Interview.Domain.Entities;

namespace Interview.Application.Questions.Mapping;

public class QuestionMappingProfile : Profile
{
    public QuestionMappingProfile()
    {
        // Entity -> DTO
        CreateMap<Question, QuestionDto>()
            .ForMember(d => d.Difficulty, o => o.MapFrom(s => (int)s.Difficulty));

        // Create DTO -> Entity (map ALL required fields explicitly)
        CreateMap<CreateQuestionRequest, Question>()
            .ForMember(d => d.Id, o => o.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.Technology, o => o.MapFrom(s => s.Technology))
            .ForMember(d => d.Text, o => o.MapFrom(s => s.Text))
            .ForMember(d => d.Answer, o => o.MapFrom(s => s.Answer))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.IsActive))
            .ForMember(d => d.Difficulty, o => o.MapFrom(s => (Difficulty)s.Difficulty))
            .ForMember(d => d.CreatedUtc, o => o.MapFrom(_ => DateTime.UtcNow));

        // Update DTO -> Entity (do NOT change Id or CreatedUtc)
        CreateMap<UpdateQuestionRequest, Question>()
            .ForMember(d => d.Technology, o => o.MapFrom(s => s.Technology))
            .ForMember(d => d.Text, o => o.MapFrom(s => s.Text))
            .ForMember(d => d.Answer, o => o.MapFrom(s => s.Answer))
            .ForMember(d => d.IsActive, o => o.MapFrom(s => s.IsActive))
            .ForMember(d => d.Difficulty, o => o.MapFrom(s => (Difficulty)s.Difficulty))
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedUtc, o => o.Ignore());
    }
}
