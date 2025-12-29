using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Bus:BaseEntity
{
    public string PlateNumber { get; set; }
    public int SeatCount { get; set; }
    public string SeatDesign { get; set; }

    public ICollection<Seat>? Seats { get; set; }
    public ICollection<Voyage>? Voyages { get; set; }


}
