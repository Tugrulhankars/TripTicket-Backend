using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Payment:BaseEntity
{
    // Direkt bilete bağla
    public int TicketId { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "TRY";

    public string PaymentMethod { get; set; } = null!;
    public string Status { get; set; } = null!;
    // PENDING, SUCCESS, FAILED, REFUNDED

    public string? TransactionId { get; set; }
    public string? Provider { get; set; }

    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<Ticket> Ticket { get; set; } = null!;
    public Reservation? Reservation { get; set; }


}
