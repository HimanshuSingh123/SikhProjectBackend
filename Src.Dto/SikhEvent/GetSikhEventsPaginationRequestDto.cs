namespace Src.Dto.SikhEvent;

public class GetSikhEventsPaginationRequestDto
{
    public required int PageNumber { get; init; }
    public required int PageSize { get; init; }
}

