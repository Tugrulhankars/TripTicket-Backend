using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Ticket:BaseEntity
{
    public int? ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

    public int VoyageId { get; set; }
    public Voyage Voyage { get; set; } = null!;

    public int SeatId { get; set; }
    public Seat Seat { get; set; } = null!;

    public int PassengerId { get; set; }
    public Passenger Passenger { get; set; } = null!;

    public string TicketNo { get; set; } = Guid.NewGuid().ToString();
    public decimal TicketPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public string QrCode { get; set; } = null!;
    public int PaymentId { get; set; }               // ✅ EKLENDİ
    public Payment Payment { get; set; } = null!;
}
