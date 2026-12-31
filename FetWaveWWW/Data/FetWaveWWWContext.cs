using MeetWave.Data.DTOs.Email;
using MeetWave.Data.DTOs.Events;
using MeetWave.Data.DTOs.Messages;
using MeetWave.Data.DTOs.Payments;
using MeetWave.Data.DTOs.Profile;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MeetWave.Data;

public class MeetWaveContext(DbContextOptions<MeetWaveContext> options) : IdentityDbContext(options)
{
    public DbSet<CalendarEvent> Events { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<DressCode> DressCodes { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<EventRSVP> RSVPs { get; set; }
    public DbSet<RSVPState> RSVPStates { get; set; }
    public DbSet<CheckinCode> CheckinCodes { get; set; }

    public DbSet<MessageThread> MessageThreads { get; set; }
    public DbSet<MessageLine> MessageLines { get; set; }
    public DbSet<MessageRecipient> MessageRecipients { get; set; }
    public DbSet<MessageRead> MessageReads { get; set; }

    public DbSet<UserProfile> Profiles { get; set; }
    public DbSet<UserPronouns> Pronouns { get; set; }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderReceipt> Receipts { get; set; }

    public DbSet<EventInventory> Inventory { get; set; }

    public virtual DbSet<ScheduledEmail> EmailQueue { get; set; }
    public virtual DbSet<ScheduledMessage> MessageQueue { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);

        builder.Entity<CalendarEvent>()
            .HasMany(e => e.DressCodes)
            .WithMany(e => e.Events);

        builder.Entity<CalendarEvent>()
            .HasMany(e => e.Categories)
            .WithMany(e => e.Events);
    }
}
