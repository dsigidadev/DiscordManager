using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class WalletTypeConfiguration : IdentityTypeConfiguration<Wallet>
{
    protected override void AddConfigure(EntityTypeBuilder<Wallet> builder)
    {
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Ignore(x => x.DomainEvents);
    }
}
