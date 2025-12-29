using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Repositories
{
    public class PassengerRepository : EfRepositoryBase<Passenger, int>,IPassengerRepository
    {
        public PassengerRepository(AppDbContext context) : base(context)
        {
        }
    }
}
