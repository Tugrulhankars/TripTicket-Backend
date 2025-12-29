using Application.Features.Voyages.Commands.Create;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Voyages.Command.Create;

public class CreateVoyageCommand:IRequest<CreateVoyageResponse>
{
    public string SourceCity { get; set; }
    public string DestinationCity { get; set; }
    public DateTime VoyageDate { get; set; }
    public TimeSpan StartDate { get; set; }
    public TimeSpan EndDate { get; set; }
    public decimal Price { get; set; }
    public int? BusId { get; set; }
}
