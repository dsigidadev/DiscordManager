using HackerSpace.ServerManager.Domain;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class ItemTypeConfiguration : IdentityTypeConfiguration<Item>
{
    protected override void AddConfigure(EntityTypeBuilder<Item> builder)
    {
        builder.OwnsOne(p => p.Rarity,
            s => s.Property(r => r.Value).HasColumnName("Rarity"));
        
        builder.OwnsOne(p => p.Type,
            s => s.Property(r => r.Value).HasColumnName("Type"));
        
        
    }
}
