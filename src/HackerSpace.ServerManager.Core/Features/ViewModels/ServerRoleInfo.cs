using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core.Features.ViewModels;

public record ServerRoleInfo(ulong Id, string Name, int Level);
