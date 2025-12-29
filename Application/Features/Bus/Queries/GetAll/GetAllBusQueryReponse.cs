using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Bus.Queries.GetAll;

public class GetAllBusQueryReponse
{
    public int Id { get; set; }
    public string PlateNumber { get; set; }
    public string SeatDesign { get; set; }
    public int SeatCount { get; set; }
}
