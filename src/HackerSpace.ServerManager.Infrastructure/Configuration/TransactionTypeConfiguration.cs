using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class TransactionTypeConfiguration : IdentityTypeConfiguration<Transaction>
{
    protected override void AddConfigure(EntityTypeBuilder<Transaction> builder)
    {
        builder.Property(x => x.Id).UseIdentityColumn();

        builder.OwnsOne(m => m.Metadata, metadataBuilder =>
        {
            metadataBuilder.Property(p => p.Type);
            metadataBuilder.Property(p => p.Description);
            metadataBuilder.Property(p => p.ItsWriteOff);
            metadataBuilder.Property(p => p.Created);
        });
    }
}
