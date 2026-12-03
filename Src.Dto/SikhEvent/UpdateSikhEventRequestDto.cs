using Microsoft.AspNetCore.Mvc;
using Src.Api.ModelBinders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Src.Dto.SikhEvent;

public record UpdateSikhEventRequestDto
{
    public required int SubmissionId { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }

    [ModelBinder(typeof(BytesToImage))]
    public byte[]? Image { get; init; }
    public string? Location { get; init; }
    public string? ContactInfo { get; init; }
    public DateTime? EventDateTime { get; init; }
    public float? Lat { get; init; }
    public float? Lon { get; init; }

    public Dictionary<string, object?> getMaterials()
    {
        return new Dictionary<string, object?>
        {
            { "SubmissionId", SubmissionId },
            { "Title", Title },
            { "Description", Description },
            { "Image", Image },
            { "Location", Location },
            { "ContactInfo", ContactInfo },
            { "EventDateTime", EventDateTime },
            { "Lat", Lat },
            { "Lon", Lon }
        };
    }
}

