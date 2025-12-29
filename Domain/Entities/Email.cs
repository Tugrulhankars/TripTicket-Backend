using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Email:BaseEntity
{
    public string EmailTo { get; set; }
    public string EmailFrom { get; set; }
    public string Content { get; set; }
    public string Body { get; set; }

}
