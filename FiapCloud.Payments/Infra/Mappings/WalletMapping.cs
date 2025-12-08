using FiapCloud.Payments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FiapCloud.Payments.Infra.Mappings;

public class WalletMapping : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");

        builder.HasKey(w => w.UserId);

        builder.Property(w => w.Balance)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(w => w.UpdatedAt)
            .IsRequired();
    }
}
