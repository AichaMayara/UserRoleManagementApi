//The DbContext is the bridge between your C# code and the database,
// managing entities, connections, and data operations like queries and migrations.
using Microsoft.EntityFrameworkCore;
using UserRoleManagementApi.Models;

namespace UserRoleManagementApi.Data
{
    public class ApplicationDbContext : DbContext//DbContext is the main connection to the database.
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        //Each DbSet<T> represents a table in your database:
        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Role> Roles { get; set; }
        
        


        // This method runs when the app starts to set up how your
        //  database should understand your model relationships.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            base.OnModelCreating(modelBuilder);

        // User-Role many-to-many
        modelBuilder.Entity<User>()
            .HasMany(u => u.Roles)
            .WithMany(r => r.Users)
            .UsingEntity(j => j.ToTable("UserRoles"));

        // User-Post one-to-many
        modelBuilder.Entity<User>()
            .HasMany(u => u.Posts)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId);
        }
    }
}