using MediatR;
using Microsoft.Extensions.Logging;
using Src.Application.Interfaces;

namespace Src.Application.Features.SikhEvent.Commands;

public class UpdateSikhEventCommandHandler : IRequestHandler<UpdateSikhEventCommand, bool>
{
    private readonly ILogger<UpdateSikhEventCommandHandler> _logger;
    private readonly ISikhEventRepository _repository;

    public UpdateSikhEventCommandHandler(ILogger<UpdateSikhEventCommandHandler> logger, ISikhEventRepository repository)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public async Task<bool> Handle(UpdateSikhEventCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("User {Username} requested Sikh event update for submission {SubmissionId}", request.Username, request.Request.SubmissionId);

        try
        {
            var response = await _repository.UpdateSikhEvent(request.Request, cancellationToken);

            if (response == null)
            {
                throw new InvalidOperationException("Sikh event update returned null.");
            }
            else if (response == false)
            {
                return false;
            }

            _logger.LogInformation(
                "Successfully updated Sikh event for user {Username}:" +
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
            _logger.LogInformation("Sikh event update cancelled for submission {SubmissionId}, requested by user {Username}", request.Request.SubmissionId, request.Username);

            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update Sikh event for submission {SubmissionId}, requested by user {Username}", request.Request.SubmissionId, request.Username);

            throw;
        }
    }
}