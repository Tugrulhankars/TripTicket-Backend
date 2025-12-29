using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Bus.Commands.Create;

public class CreateBusCommand:IRequest<CreateBusResponse>
{
    public string PlateNumber { get; set; }
    public int SeatCount { get; set; }
    public string SeatDesign { get; set; }
}
