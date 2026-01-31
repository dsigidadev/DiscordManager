using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class LimitationsTypeConfiguration : IdentityTypeConfiguration<Limitations>
{
    protected override void AddConfigure(EntityTypeBuilder<Limitations> builder)
    {
        builder.Property(l => l.Id).UseIdentityColumn();
        builder.Property(l => l.Level).HasDefaultValue(0);

        builder.HasData(new Limitations()
        {
            Id = 1,
            Description = "None",
            Level = 0
        });
    }
}
