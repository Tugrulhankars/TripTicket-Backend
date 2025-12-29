using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Seat:BaseEntity
{
    public int BusId { get; set; }
    public int SeatNumber { get; set; }
    public bool IsWindow { get; set; }
    public bool IsAisle { get; set; }
    public Bus Bus { get; set; }

}
