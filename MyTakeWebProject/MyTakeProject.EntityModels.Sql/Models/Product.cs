using System;
using System.Collections.Generic;

namespace MyTakeProject.EntityModels.Sql.Models;

public partial class Product
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();

    public virtual ICollection<ProductMetadatum> ProductMetadata { get; set; } = new List<ProductMetadatum>();
}
