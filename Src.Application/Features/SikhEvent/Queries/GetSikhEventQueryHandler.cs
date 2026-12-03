using MediatR;
using Microsoft.Extensions.Logging;
using Src.Application.Interfaces;
using Src.Domain.SikhEvent;

namespace Src.Application.Features.SikhEvent.Queries;

public class GetSikhEventQueryHandler : IRequestHandler<GetSikhEventQuery, GetSikhEventResponse>
{
    private readonly ILogger<GetSikhEventQueryHandler> _logger;
    private readonly ISikhEventRepository _repository;

    public GetSikhEventQueryHandler(ILogger<GetSikhEventQueryHandler> logger, ISikhEventRepository repository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<GetSikhEventResponse> Handle(GetSikhEventQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "User {Username} requested Sikh event for submission {SubmissionId}",
            request.Username,
            request.SubmissionId);

        try
        {
            var response = await _repository.GetSikhEvent(request.SubmissionId, cancellationToken);

            if (response is null)
            {
                throw new InvalidOperationException($"No Sikh event found for submission {request.SubmissionId}.");
            }

            _logger.LogInformation(
                "Successfully retrieved Sikh event for user {Username}:" +
                " SubmissionId {SubmissionId}," +
                " Title {Title}," +
                " Description {Description}," +
                " Location {Location}," +
                " ContactInfo {ContactInfo}," +
                " EventDateTime {EventDateTime}," +
                " Latitude {Latitude}," +
                " Longitude {Longitude}," +
                " ImagePreviewLength {ImagePreviewLength} bytes",
                request.Username,
                response.SubmissionId,
                response.Title,
                response.Description,
                response.Location,
                response.ContactInfo,
                response.EventDateTime,
                response.Lat,
                response.Lon,
                response.Image?.Length ?? 0);

            return response;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Sikh event retrieval cancelled for submission {SubmissionId}, requested by user {Username}",
                request.SubmissionId,
                request.Username);

            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to retrieve Sikh event for submission {SubmissionId}, requested by user {Username}",
                request.SubmissionId,
                request.Username);

            throw;
        }
    }
}
