using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Src.Domain.SikhEvent;

public class GetSikhEventsPaginationRequest
{
    public required int PageNumber { get; init; }
    public required int PageSize { get; init; }
}

