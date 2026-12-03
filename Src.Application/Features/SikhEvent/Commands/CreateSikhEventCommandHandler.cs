using MediatR;
using Microsoft.Extensions.Logging;
using Src.Application.Interfaces;

namespace Src.Application.Features.SikhEvent.Commands;

public class CreateSikhEventCommandHandler : IRequestHandler<CreateSikhEventCommand, bool>
{
    private readonly ILogger<CreateSikhEventCommandHandler> _logger;
    private readonly ISikhEventRepository _repository;

    public CreateSikhEventCommandHandler(ILogger<CreateSikhEventCommandHandler> logger, ISikhEventRepository repository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<bool> Handle(CreateSikhEventCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "User {Username} requested Sikh event creation for submission {SubmissionId}",
            request.Username,
            request.Request.SubmissionId);

        try
        {
            var response = await _repository.CreateSikhEvent(request.Request, cancellationToken);

            if(response == false)
            {
                _logger.LogWarning(
                    "Sikh event creation skipped because an event already exists for submission {SubmissionId}, requested by user {Username}",
                    request.Request.SubmissionId,
                    request.Username);
                return false;
            }

            _logger.LogInformation(
                "Successfully created Sikh event for user {Username}:" +
                " SubmissionId {SubmissionId}," +
                " Title {Title}," +
                " Description {Description}," +
                " Location {Location}," +
                " ContactInfo {ContactInfo}," +
                " EventDateTime {EventDateTime}," +
                " Latitude {Latitude}," +
                " Longitude {Longitude}," +
                " ImageSize {ImageSize} bytes",
                request.Username,
                request.Request.SubmissionId,
                request.Request.Title,
                request.Request.Description,
                request.Request.Location,
                request.Request.ContactInfo,
                request.Request.EventDateTime,
                request.Request.Lat,
                request.Request.Lon,
                request.Request.Image?.Length ?? 0);

            return true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Sikh event creation cancelled for submission {SubmissionId}, requested by user {Username}",
                request.Request.SubmissionId,
                request.Username);

            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create Sikh event for submission {SubmissionId}, requested by user {Username}",
                request.Request.SubmissionId,
                request.Username);

            throw;
        }
    }
}