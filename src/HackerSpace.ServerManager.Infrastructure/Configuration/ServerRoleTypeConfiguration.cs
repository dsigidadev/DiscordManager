using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Infrastructure.Configuration;

internal class ServerRoleTypeConfiguration : IdentityTypeConfiguration<ServerRole>
{
    protected override void AddConfigure(EntityTypeBuilder<ServerRole> builder)
    {
        builder.HasData(
            new ServerRole(1142406308142792794, "Junior", 10, "<:Junior:1155495894146355341>"),
            new ServerRole(1142408211568267356, "User", 5, "<:User:1155496112078209025>"),
            new ServerRole(1142408184510816328, "Hacker", 15, "<:Hacker:1155495850030678198>"),
            new ServerRole(625725858140913692, "Undefine", 0, "<:Undefined:1155496153224323123>"));
    }
}
