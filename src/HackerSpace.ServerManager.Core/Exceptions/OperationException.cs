using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Core;

public class OperationException : Exception
{
    public OperationException(string operationType, string reason)
        : base($"Operation: {operationType} error. Reason {reason}") { }
}