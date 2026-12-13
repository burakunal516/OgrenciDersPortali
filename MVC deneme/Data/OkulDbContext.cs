using Microsoft.EntityFrameworkCore;
using OgrenciDersPortali.Models;

namespace OgrenciDersPortali.Data
{
    public class OkulDbContext : DbContext
    {
        public OkulDbContext(DbContextOptions<OkulDbContext> options) : base(options)
        {
        }

        // SQL'deki "Ogrenciler" tablosunu temsil eden satır
        public DbSet<Ogrenci> Ogrenciler { get; set; }
    }
}