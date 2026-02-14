using Dotnet_API_12_.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet_API_12_.Data
{
    public class HospitalContextDb : DbContext
    {
        public HospitalContextDb(DbContextOptions<HospitalContextDb> options) : base(options) { }

        public DbSet<Hospital> Hospitals => Set<Hospital>();
        public DbSet<User> Users => Set<User>();

    }
}
