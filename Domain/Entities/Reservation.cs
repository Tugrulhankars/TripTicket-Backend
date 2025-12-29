using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Reservation : BaseEntity
{
    public int VoyageId { get; set; }
    public Voyage Voyage { get; set; } = null!;

    public int SeatId { get; set; }           // eğer rezervasyon birden fazla seat tutuyorsa bunu kaldır, ticket üzerinden seat bağla
    public Seat? Seat { get; set; }           // alternatif: tek seat ise kullan

    public int PassengerId { get; set; }
    public Passenger Passenger { get; set; } = null!;

    public DateTime ReservedDate { get; set; }
    public DateTime ExpiresDate { get; set; }
    public ReservationStatus ReservationStatus { get; set; }

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public Payment? Payment { get; set; }     // 0..1 ödeme
    public int? PaymentId { get; set; }       // opsiyonel FK
}

