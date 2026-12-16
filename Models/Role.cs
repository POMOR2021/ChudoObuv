using System;
using System.Collections.Generic;

namespace ChudoObuv.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Appuser> Appusers { get; set; } = new List<Appuser>();
}
