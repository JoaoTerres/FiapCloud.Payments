using FiapCloud.Payments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloud.Payments.Infra.Mappings;

public class TransactionHistoryMapping : IEntityTypeConfiguration<TransactionHistory>
{
    public void Configure(EntityTypeBuilder<TransactionHistory> builder)
    {
        builder.ToTable("TransactionHistories");

        // Primary Key
        builder.HasKey(t => t.Id);

        // UserId
        builder.Property(t => t.UserId)
            .IsRequired();

        // Amount
        builder.Property(t => t.Amount)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        // Type (enum)
        builder.Property(t => t.Type)
            .HasConversion<int>()
            .IsRequired();

        // Timestamp
        builder.Property(t => t.Timestamp)
            .IsRequired();
    }
}
