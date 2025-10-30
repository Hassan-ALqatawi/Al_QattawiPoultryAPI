using Al_QattawiPoultryAPI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace Al_QattawiPoultryAPI.Data
{
    public class AppDbContext : IdentityDbContext<UserMaing>
    {

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<SliderDTO> Sliders { get; set; }
        public DbSet<ServiceDTO> Catogres { get; set; }
        public DbSet<ProtactedDTO> Protacteds { get; set; }
        public DbSet<ContactDTO> Contacts { get; set; }
        public DbSet<OurBusinessDTO> OurBusiness { get; set; }
        public DbSet<PushSubscriptionModel> PushSubscriptions { get; set; }
    }
}
