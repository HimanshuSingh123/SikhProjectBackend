using Microsoft.EntityFrameworkCore;
using Src.Application.Interfaces;
using Src.Domain.Entities;
using Src.Domain.SikhEvent;
using Src.Infrastructure.Persistance;

namespace Src.Infrastructure.Repository;

public class SikhEventRepository : ISikhEventRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SikhEventRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<GetSikhEventResponse?> GetSikhEvent(int submissionId, CancellationToken cancellationToken)
    {
        var sikhEvent = await _dbContext.SikhEvent.SingleOrDefaultAsync(se => se.SubmissionId == submissionId, cancellationToken);

        if(sikhEvent == null)
        {
            return null;
        }

        return ToResponse(sikhEvent);
    }

    public async Task<IEnumerable<GetSikhEventResponse>> GetSikhEventPagination(GetSikhEventsPaginationRequest request, CancellationToken cancellationToken)
    {
        var sikhEvents = await _dbContext.SikhEvent
            .AsNoTracking()
            .OrderBy(se => se.SubmissionId)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return sikhEvents.Select(ToResponse).ToList();
    }

    private static GetSikhEventResponse ToResponse(SikhEvent sikhEvent)
    {
        return new GetSikhEventResponse
        {
            SubmissionId = sikhEvent.SubmissionId,
            Title = sikhEvent.Title,
            Description = sikhEvent.Description,
            Image = sikhEvent.Image[..Math.Min(sikhEvent.Image.Length, 15)],
            Location = sikhEvent.Location,
            ContactInfo = sikhEvent.ContactInfo,
            EventDateTime = sikhEvent.EventDateTime,
            Lat = sikhEvent.lat,
            Lon = sikhEvent.lon
        };
    }

    public async Task<bool> CreateSikhEvent(CreateSikhEventRequest request, CancellationToken cancellationToken)
    {
        var sikhEventExists = await _dbContext.SikhEvent.AnyAsync(se => se.SubmissionId == request.SubmissionId, cancellationToken);

        if (sikhEventExists)
        {
            return false;
        }

        var sikhEvent = new SikhEvent
        {
            SubmissionId = request.SubmissionId,
            Title = request.Title,
            Description = request.Description,
            Image = request.Image,
            Location = request.Location,
            ContactInfo = request.ContactInfo,
            EventDateTime = request.EventDateTime,
            lat = request.Lat ?? 0f,
            lon = request.Lon ?? 0f
        };

        _dbContext.SikhEvent.Add(sikhEvent);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool?> UpdateSikhEvent(UpdateSikhEventRequest request, CancellationToken cancellationToken)
    {
        var sikhEvent = await _dbContext.SikhEvent.SingleOrDefaultAsync(se => se.SubmissionId == request.SubmissionId);
        if( sikhEvent == null)
        {
            return null;
        }
        var materials = request.getMaterials();

        foreach (var material in materials)
        {
            if (material.Value == null)
            {
                continue;
            }

            switch (material.Key)
            {
                case "Title":
                    sikhEvent.Title = (string)material.Value;
                    continue;

                case "Description":
                    sikhEvent.Description = (string)material.Value;
                    continue;

                case "Image":
                    sikhEvent.Image = (byte[])material.Value;
                    continue;

                case "Location":
                    sikhEvent.Location = (string)material.Value;
                    continue;

                case "ContactInfo":
                    sikhEvent.ContactInfo = (string)material.Value;
                    continue;

                case "EventDateTime":
                    sikhEvent.EventDateTime = (DateTime)material.Value;
                    continue;

                case "Lat":
                    sikhEvent.lat = (float)material.Value;
                    continue;

                case "Lon":
                    sikhEvent.lon = (float)material.Value;
                    continue;
            }
        }
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
    
}

