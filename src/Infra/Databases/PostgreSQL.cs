
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payment.Domain.Entities;

namespace Payment.Infra.Databases
{
    public class PostgreSQLDbContext(DbContextOptions<PostgreSQLDbContext> options) : DbContext(options)
    {
        public DbSet<PaymentEntity> Payments { get; set; }
        public DbSet<RefundEntity> Refunds { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PaymentEntity>(ConfigurePayment);
            modelBuilder.Entity<RefundEntity>(ConfigureRefund);
        }

        private void ConfigurePayment(EntityTypeBuilder<PaymentEntity> builder)
        {
            builder.ToTable("Payments");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Reference)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.ExternalPaymentId)
                   .HasMaxLength(150);

            builder.Property(p => p.Currency)
                   .HasMaxLength(10);

            builder.Property(p => p.ExternalClientId)
                   .HasMaxLength(150);

            builder.Property(p => p.ExternalServiceId)
                   .HasMaxLength(500);

            builder.Property(p => p.Notes)
                   .HasMaxLength(500);

            builder.Property(p => p.Method)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.Property(p => p.Status)
                   .HasConversion<string>()
                   .HasMaxLength(50);

            builder.HasIndex(p => p.Reference)
                   .IsUnique();

            builder.HasIndex(p => p.ExternalPaymentId);

            builder.HasMany(p => p.Refunds)
                   .WithOne(r => r.Payment)
                   .HasForeignKey(r => r.PaymentId);
        }

        private void ConfigureRefund(EntityTypeBuilder<RefundEntity> builder)
        {
            builder.ToTable("Refunds");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Reason)
                   .HasMaxLength(255);
        }
    }
}
