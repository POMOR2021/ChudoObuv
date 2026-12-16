using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Size
{
    public decimal Value { get; set; }

    public virtual ICollection<Productsize> Productsizes { get; set; } = new List<Productsize>();
}
