using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreatedDate { get; set; }= DateTime.Now;
    public string? CreatedBy { get; set; } 

    public DateTime? UpdatedDate { get; set; }=DateTime.Now;
    public string? UpdatedBy { get; set; }

    public DateTime? DeletedDate { get; set; }= DateTime.Now;
    public string? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }
    public byte[] RawVersion { get; set; }
}
