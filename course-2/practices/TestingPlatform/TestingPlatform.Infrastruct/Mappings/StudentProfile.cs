using AutoMapper;
using TestingPlatform.Application.DTOs;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastruct.Mappings;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDTO>()
            .ForMember(d => d.User, opt => opt.MapFrom(s => s.User))
            .ForMember(d => d.Groups, opt => opt.MapFrom(s => s.Groups));

        CreateMap<StudentDTO, Student>()
            .ForMember(d => d.User, opt => opt.Ignore())
            .ForMember(d => d.Groups, opt => opt.Ignore());
    }
}