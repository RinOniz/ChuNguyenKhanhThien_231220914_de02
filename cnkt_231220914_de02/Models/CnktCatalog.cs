using System;
using System.Collections.Generic;

namespace cnkt_231220914_de02.Models;

public partial class CnktCatalog
{
    public string CnktId { get; set; } = null!;

    public string? CnktCateName { get; set; }

    public double? CnktCatePrice { get; set; }

    public double? CnktCateQty { get; set; }

    public string? CnktPicture { get; set; }

    public bool? CnktCateActive { get; set; }
}
