using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class UserTypeConfiguration : IdentityTypeConfiguration<User>
{
    protected override void AddConfigure(EntityTypeBuilder<User> builder)
    {
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Ignore(x => x.DomainEvents);
    }
}
