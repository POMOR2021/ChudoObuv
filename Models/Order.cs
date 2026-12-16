using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly Orderdate { get; set; }

    public int Userid { get; set; }

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();

    public virtual Appuser User { get; set; } = null!;
}
