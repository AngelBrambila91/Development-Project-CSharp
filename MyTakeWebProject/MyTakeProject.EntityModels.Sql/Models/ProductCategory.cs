using System;
using System.Collections.Generic;

namespace MyTakeProject.EntityModels.Sql.Models;

public partial class ProductCategory
{
    public int Id { get; set; }

    public Guid ProductId { get; set; }

    public string Category { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
