using System;
using System.Collections.Generic;

namespace NguyenThiGiang_231230754_de02.Models;

public partial class HvtCatalog
{
    public int HvtId { get; set; }

    public string HvtCateName { get; set; } = null!;

    public decimal? HvtCatePrice { get; set; }

    public int HvtCateQty { get; set; }

    public string? HvtPicture { get; set; }

    public bool HvtCateActive { get; set; }
}
