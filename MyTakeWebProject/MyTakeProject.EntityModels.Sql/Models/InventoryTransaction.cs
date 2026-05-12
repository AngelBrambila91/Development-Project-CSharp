using System;
using System.Collections.Generic;

namespace MyTakeProject.EntityModels.Sql.Models;

public partial class InventoryTransaction
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public int Quantity { get; set; }

    public string TransactionType { get; set; } = null!;

    public DateTime Timestamp { get; set; }

    public bool Reversed { get; set; }

    public Guid? RelatedTransactionId { get; set; }

    public virtual Product Product { get; set; } = null!;
}
