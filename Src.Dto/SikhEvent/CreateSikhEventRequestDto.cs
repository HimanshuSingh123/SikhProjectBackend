using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Src.Api.ModelBinders;

namespace Src.Dto.SikhEvent;

public record CreateSikhEventRequestDto
{
    public required int SubmissionId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    [ModelBinder(typeof(BytesToImage))]
    public required byte[] Image { get; init; }
    public required string Location { get; init; }
    public required string ContactInfo { get; init; }
    public required DateTime EventDateTime { get; init; }
    public float? Lat { get; init; }
    public float? Lon { get; init; }
}

