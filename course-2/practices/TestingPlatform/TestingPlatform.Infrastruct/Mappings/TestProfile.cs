using AutoMapper;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastruct.Mappings;

public class TestProfile : Profile
{
    public TestProfile()
    {
        CreateMap<Test, TestDTO>()
            .ForMember(d => d.Students, opt => opt.MapFrom(s => s.Students))
            .ForMember(d => d.Groups, opt => opt.MapFrom(s => s.Groups))
            .ForMember(d => d.Courses, opt => opt.MapFrom(s => s.Courses))
            .ForMember(d => d.Projects, opt => opt.MapFrom(s => s.Projects))
            .ForMember(d => d.Directions, opt => opt.MapFrom(s => s.Directions));

        CreateMap<TestDTO, Test>()
            .ForMember(d => d.Students, opt => opt.Ignore())
            .ForMember(d => d.Groups, opt => opt.Ignore())
            .ForMember(d => d.Courses, opt => opt.Ignore())
            .ForMember(d => d.Projects, opt => opt.Ignore())
            .ForMember(d => d.Directions, opt => opt.Ignore());
    }
}
