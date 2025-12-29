using Application.Features.Bus.Commands.Create;
using Application.Features.Bus.Queries.GetAll;
using AutoMapper;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Bus.Mappings;

public class BusMapping:Profile
{
    public BusMapping()
    {
       CreateMap<CreateBusCommand,Domain.Entities.Bus>().ReverseMap();
       CreateMap<Domain.Entities.Bus, GetAllBusQueryReponse>().ReverseMap();
    }
}
