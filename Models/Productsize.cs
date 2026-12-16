using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Productsize
{
    public int Id { get; set; }

    public int Productid { get; set; }

    public decimal Sizevalue { get; set; }

    public int Quantity { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual Product Product { get; set; } = null!;

    public virtual Size SizevalueNavigation { get; set; } = null!;
}
