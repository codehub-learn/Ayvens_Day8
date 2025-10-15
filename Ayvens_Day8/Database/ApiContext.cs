using Microsoft.EntityFrameworkCore;
using Ayvens_Day8.Domain;
namespace Ayvens_Day8.Database
{
    public class ApiContext : DbContext
    {
        public ApiContext(DbContextOptions<ApiContext> options) : base(options) { }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Car> Cars { get; set; }
    }
}
