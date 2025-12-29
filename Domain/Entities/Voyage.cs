using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Voyage:BaseEntity
{
    public string SourceCity { get; set; }
    public string DestinationCity { get; set; }
    public DateTime VoyageDate { get; set; }
    public TimeSpan StartDate { get; set; }
    public TimeSpan EndDate { get; set; }
    public decimal Price { get; set; }
    public int BusId { get; set; }
    public Bus Bus { get; set; }
    public VoyageStatus VoyageStatus { get; set; }
    public ICollection<Reservation> Reservations { get; set; }
    public ICollection<Ticket> Tickets { get; set; }
}
