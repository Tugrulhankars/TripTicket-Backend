using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Persistance.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Repositories;

public class UserRepository : EfRepositoryBase<User, int>,IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }
}
