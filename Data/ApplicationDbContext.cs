using Microsoft.EntityFrameworkCore;
using SurgeonQualityDashboard.Core.Model;

namespace SurgeonQualityDashboard.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            /** **/
            // Apply default value for Deleted to all entities inheriting from BaseEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.Deleted))
                        .HasDefaultValue(false);
                    modelBuilder.Entity(entityType.ClrType)
                        .Property(nameof(BaseEntity.DateEntered))
                        .HasDefaultValueSql("GETDATE()");
                }
            }
            /** **/
            modelBuilder.Entity<Surgeon>(entity =>
            {
                entity.HasIndex(s => s.Npi).IsUnique();
                entity.HasAlternateKey(s => s.Npi);
                
            });

            modelBuilder.Entity<Procedure>().HasOne(p => p.Surgeon).WithMany(s => s.Procedures).HasForeignKey(p => p.SurgeonNpi).HasPrincipalKey(s => s.Npi);

         }


        public DbSet<Surgeon> Surgeons { get; set; }
        public DbSet<Procedure> Procedures { get; set; }
        public DbSet<ProcedureLog> ProcedureLogs { get; set; }
        public DbSet<Complication> Complications { get; set; }

    }
}