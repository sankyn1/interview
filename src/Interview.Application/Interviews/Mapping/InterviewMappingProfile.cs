using AutoMapper;
using Interview.Domain.Entities;
using Interview.Application.Interviews.Dto;

namespace Interview.Application.Interviews.Mapping;

public class InterviewMappingProfile : Profile
{
    public InterviewMappingProfile()
    {
        CreateMap<Interview.Domain.Entities.Interview, InterviewSummaryDto>()
            .ForMember(d => d.Id, m => m.MapFrom(s => s.Id))
            .ForMember(d => d.Title, m => m.MapFrom(s => s.Title))
            .ForMember(d => d.CandidateName, m => m.MapFrom(s => s.CandidateName))
            .ForMember(d => d.StartsUtc, m => m.MapFrom(s => s.StartsUtc))
            .ForMember(d => d.DurationMinutes, m => m.MapFrom(s => s.DurationMinutes))
            .ForMember(d => d.Status, m => m.MapFrom(s => s.Status));

        CreateMap<CreateInterviewRequest, Interview.Domain.Entities.Interview>()
            .ForMember(d => d.Id, m => m.Ignore())
            .ForMember(d => d.CreatedUtc, m => m.Ignore());
    }
}
