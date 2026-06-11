using Microsoft.EntityFrameworkCore;
using Sample_Application.Models;

namespace Sample_Application.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }

        public DbSet<MeetingRoom> MeetingRooms { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
    base.OnModelCreating(modelBuilder);

            // Configure MeetingRoom
  modelBuilder.Entity<MeetingRoom>(entity =>
   {
       entity.HasKey(e => e.Id);
  entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name);
       });

            // Configure Booking
 modelBuilder.Entity<Booking>(entity =>
  {
    entity.HasKey(e => e.Id);
       entity.Property(e => e.BookedBy).IsRequired().HasMaxLength(100);
       entity.Property(e => e.Email).IsRequired();
              entity.Property(e => e.MeetingTitle).IsRequired().HasMaxLength(200);
    
             entity.HasOne(e => e.MeetingRoom)
    .WithMany(r => r.Bookings)
   .HasForeignKey(e => e.MeetingRoomId)
        .OnDelete(DeleteBehavior.Cascade);

   entity.HasIndex(e => new { e.MeetingRoomId, e.StartTime });
         });

         // Seed initial data
            SeedData(modelBuilder);
      }

    private void SeedData(ModelBuilder modelBuilder)
     {
      modelBuilder.Entity<MeetingRoom>().HasData(
        new MeetingRoom
        {
                 Id = 1,
 Name = "Conference Room A",
         Description = "Large conference room with projector and video conferencing",
      Capacity = 20,
            Location = "1st Floor",
    HasProjector = true,
          HasWhiteboard = true,
           HasVideoConference = true,
        IsActive = true
        },
                new MeetingRoom
{
        Id = 2,
               Name = "Meeting Room B",
     Description = "Small meeting room for team discussions",
        Capacity = 8,
        Location = "2nd Floor",
             HasProjector = false,
HasWhiteboard = true,
      HasVideoConference = false,
       IsActive = true
                },
        new MeetingRoom
 {
         Id = 3,
            Name = "Executive Boardroom",
        Description = "Premium boardroom with all amenities",
             Capacity = 15,
    Location = "3rd Floor",
    HasProjector = true,
         HasWhiteboard = true,
             HasVideoConference = true,
               IsActive = true
     },
      new MeetingRoom
                {
                Id = 4,
     Name = "Huddle Room",
                 Description = "Quick standup meeting space",
   Capacity = 4,
           Location = "1st Floor",
             HasProjector = false,
    HasWhiteboard = true,
        HasVideoConference = false,
          IsActive = true
            }
    );
      }
    }
}
