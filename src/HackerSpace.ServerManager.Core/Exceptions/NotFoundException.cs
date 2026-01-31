using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core;

public class NotFoundException : Exception
{
    public NotFoundException(string type, object key)
        : base($"Entity \"{type}\" ({key}) not found.") { }
}
