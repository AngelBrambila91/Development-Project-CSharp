using System;
using System.Collections.Generic;

namespace MyTakeProject.EntityModels.Sql.Models;

public partial class ProductMetadatum
{
    public int Id { get; set; }

    public Guid ProductId { get; set; }

    public string MetaKey { get; set; } = null!;

    public string? MetaValue { get; set; }

    public virtual Product Product { get; set; } = null!;
}
