using AutoMapper;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.DTOs;

namespace TestingPlatform.API.Mappings;

public class AttemptApiProfile : Profile
{
    public AttemptApiProfile()
    {
        CreateMap<CreateAttemptRequest, AttemptDTO>();
        CreateMap<UpdateAttemptRequest, AttemptDTO>();
    }
}
