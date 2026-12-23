using System.Reflection;
using GymManagement.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagement.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace GymManagement.Context;

// IdentityDbContext Non genaric --> IdentityUser
public class GymDbContext : IdentityDbContext<ApplicationUser>
{
    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder.UseSqlServer("server=.; database=GymDb;trusted_Connection=true;trustServerCertificate=true");
    //}
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Entity<ApplicationUser>(u =>
        {
            u.Property(u => u.FirstName)
            .HasColumnType("varchar")
            .HasMaxLength(50);

            u.Property(u => u.LastName)
            .HasColumnType("varchar")
            .HasMaxLength(50);
        });

        //modelBuilder.Ignore<IdentityUserClaim<string>>();
        //modelBuilder.Ignore<IdentityUserLogin<string>>();
    }

    #region DbSets
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Plan> Plans { get; set; }
    #endregion

    #region IdentityDbSets

    //public DbSet<ApplicationUser> UsersManager { get; set; }
    //public DbSet<IdentityRole> RolesManager { get; set; }
    //public DbSet<IdentityUserRole<string>> UserRolesManager { get; set; }
    #endregion
}
