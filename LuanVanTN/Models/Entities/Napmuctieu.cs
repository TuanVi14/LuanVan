using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Napmuctieu
{
    public int Napmuctieuid { get; set; }

    public int Muctieuid { get; set; }

    public int Nguoidungid { get; set; }

    public long? Giaodichid { get; set; }

    public decimal Sotien { get; set; }

    public string? Ghichu { get; set; }

    public DateOnly Ngaynap { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Giaodich? Giaodich { get; set; }

    public virtual Muctieu Muctieu { get; set; } = null!;

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
