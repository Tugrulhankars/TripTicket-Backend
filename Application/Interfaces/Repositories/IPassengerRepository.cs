using Domain.Entities;
using Infrastructure.Persistance.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories;

public interface IPassengerRepository:IAsyncRepository<Passenger,int>
{
}
