using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.Context
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Connection string adı
            var connectionString = "server=MetropolTilkisi;database=TripTicket;integrated security=SSPI;persist security info=False;Trusted_Connection=True;Encrypt=false";

            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
