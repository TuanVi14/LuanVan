using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwDongtientichluy
{
    public int? Nguoidungid { get; set; }

    public DateOnly? Ngaygiaodich { get; set; }

    public decimal? Thang { get; set; }

    public decimal? Nam { get; set; }

    public decimal? Dongtienngay { get; set; }

    public decimal? Tichluy { get; set; }
}
