using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class BotTypeConfiguration : IdentityTypeConfiguration<Bot>
{
    protected override void AddConfigure(EntityTypeBuilder<Bot> builder)
    {
        builder.Property(x => x.Id).UseIdentityColumn();    
    }
}

