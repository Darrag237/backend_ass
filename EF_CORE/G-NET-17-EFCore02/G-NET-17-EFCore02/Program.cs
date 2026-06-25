namespace G_NET_17_EFCore02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Q1
            public class Organizer
            {
                public int Id { get; set; }

                public string Name { get; set; }

                public string? CompanyName { get; set; }

                public bool IsVerified { get; set; }

                public OrganizerProfile Profile { get; set; }

                public ICollection<Event> Events { get; set; }
                    = new List<Event>();
            }

            ----------------

            Q2
            using System.ComponentModel.DataAnnotations;
            using System.ComponentModel.DataAnnotations.Schema;

            public class OrganizerProfile
            {
                [Key]
                [ForeignKey(nameof(Organizer))]
                public int OrganizerId { get; set; }

                [MaxLength(500)]
                public string Biography { get; set; }

                public string WebsiteUrl { get; set; }

                public string LogoUrl { get; set; }

                public Organizer Organizer { get; set; }
            }

            ----------------

            Q3
            public class Event
            {
                public int Id { get; set; }

                public string Title { get; set; }

                public string Description { get; set; }

                public DateTime StartDate { get; set; }

                public DateTime? EndDate { get; set; }

                public int MaxAttendees { get; set; }

                public int OrganizerId { get; set; }

                public Organizer Organizer { get; set; }

                public int? ParentEventId { get; set; }

                public Event ParentEvent { get; set; }

                public ICollection<Event> Sessions { get; set; }
                    = new List<Event>();

                public ICollection<Registration> Registrations { get; set; }
                    = new List<Registration>();
            }

            ----------------

            Q4
            public class Attendee
            {
                public int Id { get; set; }

                public string FullName { get; set; }

                public string Email { get; set; }

                public string Street { get; set; }

                public string City { get; set; }

                public string Country { get; set; }

                public string PostalCode { get; set; }

                public Badge Badge { get; set; }

                public ICollection<Registration> Registrations { get; set; }
                    = new List<Registration>();
            }

            ----------------

            Q5
            public enum BadgeTier
            {
                Standard,
                VIP
            }

            public class Badge
            {
                public int Id { get; set; }

                public string BadgeNumber { get; set; }

                public DateTime IssuedDate { get; set; }

                public BadgeTier Tier { get; set; }

                public int AttendeeId { get; set; }

                public Attendee Attendee { get; set; }
            }

            ----------------

            Q6
            public class Registration
            {
                public int AttendeeId { get; set; }

                public Attendee Attendee { get; set; }

                public int EventId { get; set; }

                public Event Event { get; set; }

                public string? NoteToOrganizer { get; set; }

                public DateTime RegisteredAt { get; set; }
            }

            ----------------

            Q7
            public class EventHubContext : DbContext
            {
                public DbSet<Organizer> Organizers { get; set; }

                public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }

                public DbSet<Event> Events { get; set; }

                public DbSet<Attendee> Attendees { get; set; }

                public DbSet<Badge> Badges { get; set; }

                public DbSet<Registration> Registrations { get; set; }

                protected override void OnConfiguring(
                    DbContextOptionsBuilder optionsBuilder)
                {
                    optionsBuilder.UseSqlServer(
                        "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True");
                }

                protected override void OnModelCreating(ModelBuilder modelBuilder)
                {
                    modelBuilder.ApplyConfiguration(
                        new OrganizerConfiguration());

                    modelBuilder.ApplyConfiguration(
                        new EventConfiguration());

                    modelBuilder.ApplyConfiguration(
                        new AttendeeConfiguration());

                    modelBuilder.ApplyConfiguration(
                        new BadgeConfiguration());

                    modelBuilder.ApplyConfiguration(
                        new RegistrationConfiguration());

                    modelBuilder.Entity<Event>()
                        .Property<DateTime>("CreatedAt");

                    modelBuilder.Entity<Event>()
                        .Property<DateTime>("LastModifiedAt");
                }
            }

            ----------------

            Q8
            public class OrganizerConfiguration
                : IEntityTypeConfiguration<Organizer>
            {
                public void Configure(
                    EntityTypeBuilder<Organizer> builder)
                {
                    builder.Property(o => o.Name)
                           .IsRequired()
                           .HasMaxLength(100);

                    builder.HasOne(o => o.Profile)
                           .WithOne(p => p.Organizer)
                           .HasForeignKey<OrganizerProfile>(
                               p => p.OrganizerId);

                    builder.HasMany(o => o.Events)
                           .WithOne(e => e.Organizer)
                           .HasForeignKey(e => e.OrganizerId);
                }
            }

            ----------------

            Q9
            public class EventConfiguration
                : IEntityTypeConfiguration<Event>
            {
                public void Configure(
                    EntityTypeBuilder<Event> builder)
                {
                    builder.Property(e => e.Title)
                           .IsRequired()
                           .HasMaxLength(200);

                    builder.HasOne(e => e.ParentEvent)
                           .WithMany(e => e.Sessions)
                           .HasForeignKey(e => e.ParentEventId)
                           .OnDelete(DeleteBehavior.Restrict);
                }
            }

            ----------------

            Q10
            public class AttendeeConfiguration
                : IEntityTypeConfiguration<Attendee>
            {
                public void Configure(
                    EntityTypeBuilder<Attendee> builder)
                {
                    builder.Property(a => a.FullName)
                           .IsRequired();

                    builder.Property(a => a.Email)
                           .IsRequired();
                }
            }

            ----------------

            Q11
            public class BadgeConfiguration
                : IEntityTypeConfiguration<Badge>
            {
                public void Configure(
                    EntityTypeBuilder<Badge> builder)
                {
                    builder.HasOne(b => b.Attendee)
                           .WithOne(a => a.Badge)
                           .HasForeignKey<Badge>(
                               b => b.AttendeeId);

                    builder.Property(b => b.BadgeNumber)
                           .IsRequired();
                }
            }

            ----------------

            Q12
            public class RegistrationConfiguration
                : IEntityTypeConfiguration<Registration>
            {
                public void Configure(
                    EntityTypeBuilder<Registration> builder)
                {
                    builder.HasKey(r =>
                        new { r.AttendeeId, r.EventId });

                    builder.HasOne(r => r.Attendee)
                           .WithMany(a => a.Registrations)
                           .HasForeignKey(r => r.AttendeeId);

                    builder.HasOne(r => r.Event)
                           .WithMany(e => e.Registrations)
                           .HasForeignKey(r => r.EventId);
                }
            }

            ----------------

            Q13
            class Program
            {
                static void Main()
                {
                    using var context = new EventHubContext();

                    context.Database.EnsureCreated();

                    Console.WriteLine("Database Created Successfully");
                }
            }

            */
        }
    }
}
