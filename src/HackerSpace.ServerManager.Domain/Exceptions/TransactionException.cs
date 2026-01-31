using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Exceptions;

public class TransactionException
{
    public TransactionException(Type transactionType, string reason)
    {
        TransactionType = transactionType;
        Reason = reason;
    }

    public Type TransactionType { get; set; }
    public string Reason { get; set; }
}
