namespace Src.Domain.SikhEvent;

public record CreateSikhEventRequest
{
    public required int SubmissionId { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public required byte[] Image { get; init; }
    public required string Location { get; init; }
    public required string ContactInfo { get; init; }
    public required DateTime EventDateTime { get; init; }
    public float? Lat { get; init; }
    public float? Lon { get; init; }
}

