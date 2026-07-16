using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StayClose.Api.Entities;
namespace StayClose.Api.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<FriendRequest> FriendRequests { get; set; }
        public DbSet<DailyPulse> DailyPulses { get; set; }
        public DbSet<Capsule> Capsules { get; set; }
        public DbSet<CapsuleRecipient> CapsuleRecipients { get; set; }
    }
}
