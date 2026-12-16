using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Orderitem
{
    public int Id { get; set; }

    public int Orderid { get; set; }

    public int Productsizeid { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Productsize Productsize { get; set; } = null!;
}
