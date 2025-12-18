using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data
{
    public class WebAPIContext : DbContext
    {
        public WebAPIContext(DbContextOptions<WebAPIContext> options)
            : base(options)
        {
        }
        
        public DbSet<ShopList> ShopList { get; set; } = default!;
        
        public DbSet<Shop> Shop { get; set; } = default!;
    }
}