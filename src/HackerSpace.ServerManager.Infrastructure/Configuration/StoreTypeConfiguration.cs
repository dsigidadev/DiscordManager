using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class StoreTypeConfiguration : IdentityTypeConfiguration<Store>
{
    protected override void AddConfigure(EntityTypeBuilder<Store> builder)
    {
        builder.Property(s => s.Id).UseIdentityColumn();
        builder.Property(s => s.Price).HasDefaultValue(0);
        builder.Property(s => s.QuantityToBuy).HasDefaultValue(1);
    }
}
