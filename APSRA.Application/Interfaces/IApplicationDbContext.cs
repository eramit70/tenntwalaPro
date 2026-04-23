using Microsoft.EntityFrameworkCore;
using APSRA.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace APSRA.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Company> Companies { get; set; }
        DbSet<ApplicationUser> Users { get; set; }
        DbSet<Category> Categories { get; set; }
        DbSet<InventoryItem> InventoryItems { get; set; }
        DbSet<Booking> Bookings { get; set; }
        DbSet<BookingItem> BookingItems { get; set; }
        DbSet<Payment> Payments { get; set; }
        
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
