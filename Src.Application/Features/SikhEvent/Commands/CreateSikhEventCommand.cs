using MediatR;
using Src.Domain.SikhEvent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Src.Application.Features.SikhEvent.Commands;

public record CreateSikhEventCommand(String Username, CreateSikhEventRequest Request) : IRequest<bool>;

