using MediatR;
using Microsoft.Extensions.Logging;
using Src.Application.Interfaces;
using Src.Domain.SikhEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Src.Application.Features.SikhEvent.Queries;

public class GetSikhEventPaginationQueryHandler : IRequestHandler<GetSikhEventPaginationQuery, IEnumerable<GetSikhEventResponse>>
{
    private readonly ILogger<GetSikhEventPaginationQueryHandler> _logger;
    private readonly ISikhEventRepository _repository;

    public GetSikhEventPaginationQueryHandler(ILogger<GetSikhEventPaginationQueryHandler> logger, ISikhEventRepository repository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }
    public async Task<IEnumerable<GetSikhEventResponse>> Handle(GetSikhEventPaginationQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Request information with who trigged it (username is in the name)");
        try
        {
            var response = await _repository.GetSikhEventPagination(request.Request, cancellationToken);
            return response;

        } catch(OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException("some reason op got cancelled");
        }
        catch (Exception ex)
        {
            throw new Exception("some exception gg");
        }
    }
}

