using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int Subcategoryid { get; set; }

    public int Manufacturerid { get; set; }

    public string? Image { get; set; }

    public string Description { get; set; } = null!;

    public string Composition { get; set; } = null!;

    public decimal Price { get; set; }

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<Productsize> Productsizes { get; set; } = new List<Productsize>();

    public virtual Subcategory Subcategory { get; set; } = null!;
}
