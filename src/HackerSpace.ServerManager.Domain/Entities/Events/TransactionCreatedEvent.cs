using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.Domain.Events;

public class TransactionCreatedEvent : DomainEvent
{
    public ulong WalletId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public ulong From { get; set; }
    public bool ItsWriteOff { get; set; }
    public DateTimeOffset TimeOfEvent { get; set; }
}


