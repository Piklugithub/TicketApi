using Microsoft.EntityFrameworkCore;

namespace TicketApi.Models
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
       : base(options) // Call the base constructor of DbContext
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<TicketGroup> TicketGroups { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<CommentAttachment> CommentAttachments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasKey(x => x.UserId);
                e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
                e.Property(x => x.Email).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
            });

            // One TicketGroup has many Members
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(gm => gm.GroupId);

            // One TicketGroup has many Tickets
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.TicketGroup)
                .WithMany(g => g.Tickets)
                .HasForeignKey(t => t.GroupId);

            // One User can create many Tickets
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.CreatedByUser)
                .WithMany()
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // One GroupMember can be assigned many Tickets
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedMember)
                .WithMany(m => m.AssignedTickets)
                .HasForeignKey(t => t.AssignedTo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.User)
                .WithMany()                       // or .WithMany(u => u.TicketComments) if you add collection in User
                .HasForeignKey(tc => tc.UserId);

            modelBuilder.Entity<TicketComment>()
                .HasOne(tc => tc.Ticket)
                .WithMany(t => t.TicketComments)
                .HasForeignKey(tc => tc.TicketId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
