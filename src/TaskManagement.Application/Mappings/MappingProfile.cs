using AutoMapper;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

/// <summary>
/// AutoMapper profile for mapping between entities and DTOs
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Project mappings
        CreateMap<Project, ProjectDto>()
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.Timeline.StartDate))
            .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.Timeline.EndDate))
            .ForMember(dest => dest.CompletionPercentage, opt => opt.MapFrom(src => src.GetCompletionPercentage()))
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue()));

        // Task mappings
        CreateMap<ProjectTask, TaskDto>()
            .ForMember(dest => dest.IsOverdue, opt => opt.MapFrom(src => src.IsOverdue()));

        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Value));
    }
}
