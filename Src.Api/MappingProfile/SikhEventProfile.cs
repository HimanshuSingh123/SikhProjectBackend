using Mapster;
using Src.Application.Features.SikhEvent.Commands;
using Src.Application.Features.SikhEvent.Queries;
using Src.Domain.SikhEvent;
using Src.Dto.SikhEvent;

namespace Src.Api.MappingProfile;

public class SikhEventProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<(string Username, int SubmissionId), GetSikhEventQuery>()
            .Map(dest => dest.Username, src => src.Username)
            .Map(dest => dest.SubmissionId, src => src.SubmissionId);

        config.NewConfig<GetSikhEventsPaginationRequestDto, GetSikhEventsPaginationRequest>();
        config.NewConfig<(string Username, GetSikhEventsPaginationRequestDto Request), GetSikhEventPaginationQuery>()
            .Map(dest => dest.Username, src => src.Username)
            .Map(dest => dest.Request, src => src.Request);

        config.NewConfig<CreateSikhEventRequestDto, CreateSikhEventRequest>();
        config.NewConfig<(string Username, CreateSikhEventRequestDto Request), CreateSikhEventCommand>()
            .Map(dest => dest.Username, src => src.Username)
            .Map(dest => dest.Request, src => src.Request);

        config.NewConfig<UpdateSikhEventRequestDto, UpdateSikhEventRequest>();
        config.NewConfig<(string Username, UpdateSikhEventRequestDto Request), UpdateSikhEventCommand>()
            .Map(dest => dest.Username, src => src.Username)
            .Map(dest => dest.Request, src => src.Request);
    }
}

