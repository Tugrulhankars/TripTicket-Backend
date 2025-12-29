using Application.Interfaces.Repositories;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Bus.Queries.GetAll;

public class GetAllBusQueryHandler : IRequestHandler<GetAllBusQuery, List<GetAllBusQueryReponse>>
{
    private readonly IBusRepository _busRepository;
    private readonly IMapper _mapper;

    public GetAllBusQueryHandler(IBusRepository busRepository, IMapper mapper)
    {
        _busRepository = busRepository;
        _mapper = mapper;
    }

    public async Task<List<GetAllBusQueryReponse>> Handle(GetAllBusQuery request, CancellationToken cancellationToken)
    {
         List<GetAllBusQueryReponse> getAllBus = new List<GetAllBusQueryReponse>();
         ICollection<Domain.Entities.Bus> buses = await _busRepository.GetAllAsync();
        foreach (var bus in buses) 
        {
            GetAllBusQueryReponse getAll = _mapper.Map<GetAllBusQueryReponse>(bus);
            getAllBus.Add(getAll);
        }
        return getAllBus;
       
    }
}
