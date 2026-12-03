namespace Src.Dto.SikhEvent;

public class GetSikhEventsPaginationRequestDto
{
    public required int PageNumber { get; init; } = 1;
    public required int PageSize { get; init; } = 20;
}

