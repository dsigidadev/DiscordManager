using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class AccountTypeConfiguration : IdentityTypeConfiguration<Account>
{
    protected override void AddConfigure(EntityTypeBuilder<Account> builder)
    {
        builder.HasData(new Account()
        {
            Id = 3285078296,
            Name = "a1zek",
            Password = "/QINth9jGjLNzXsxnt+ZDA==;T2ZIZHotgKCMmJR++5ULCx3Jf6KU3SIAcZHAC3N0GHM=",
            Roles = Domain.Enums.Roles.Admin
        });
    }
}
