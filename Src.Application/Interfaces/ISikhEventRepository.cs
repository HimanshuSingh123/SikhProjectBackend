using Src.Domain.SikhEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Src.Application.Interfaces;

public interface ISikhEventRepository
{
    public Task<GetSikhEventResponse?> GetSikhEvent(int submissionId, CancellationToken cancellationToken);
    public Task<IEnumerable<GetSikhEventResponse>> GetSikhEventPagination(GetSikhEventsPaginationRequest request, CancellationToken cancellationToken);
    public Task<bool> CreateSikhEvent(CreateSikhEventRequest request, CancellationToken cancellationToken);
    public Task<bool?> UpdateSikhEvent(UpdateSikhEventRequest request, CancellationToken cancellationToken);
}

