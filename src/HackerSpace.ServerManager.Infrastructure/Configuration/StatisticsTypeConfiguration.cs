using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class StatisticsTypeConfiguration : IdentityTypeConfiguration<Statistics>
{
    protected override void AddConfigure(EntityTypeBuilder<Statistics> builder)
    {
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Ignore(x => x.DomainEvents);
    }
}
