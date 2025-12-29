using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Passenger:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? TC { get; set; }
    public string? PassaportNumber { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public ICollection<Reservation> Reservations { get; set; }

}
