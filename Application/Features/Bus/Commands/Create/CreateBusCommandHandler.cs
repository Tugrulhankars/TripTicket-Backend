using Application.Interfaces.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Bus.Commands.Create;

public class CreateBusCommandHandler : IRequestHandler<CreateBusCommand, CreateBusResponse>
{
    private readonly IBusRepository _busRepository;
    private readonly IMapper _mapper;

    public CreateBusCommandHandler(IBusRepository busRepository, IMapper mapper)
    {
        _busRepository = busRepository;
        _mapper = mapper;
    }

    public async Task<CreateBusResponse> Handle(CreateBusCommand request, CancellationToken cancellationToken)
    {
        Domain.Entities.Bus bus = _mapper.Map<Domain.Entities.Bus>(request);
        bus.RawVersion=Guid.NewGuid().ToByteArray();
        await _busRepository.AddAsync(bus);

        return new CreateBusResponse()
        {
            Message="Araç Başarılı bir şekilde eklendi",
            Status=true,
        };
    }
}
