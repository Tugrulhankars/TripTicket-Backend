using Application.Features.Voyages.Command.Create;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Voyages.Commands.Create;

public class CreateVoyageCommandHandler : IRequestHandler<CreateVoyageCommand, CreateVoyageResponse>
{
    public async Task<CreateVoyageResponse> Handle(CreateVoyageCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
