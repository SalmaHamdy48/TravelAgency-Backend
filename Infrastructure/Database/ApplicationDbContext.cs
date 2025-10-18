using Domain.HotelListing.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database
{
    public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    
    {
        public DbSet<Hotel> Hotels { get; set; }
        
    }
}