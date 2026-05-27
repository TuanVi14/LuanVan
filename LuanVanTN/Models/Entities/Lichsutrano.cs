using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Lichsutrano
{
    public int Lichsutranoid { get; set; }

    public int Noid { get; set; }

    public int Nguoidungid { get; set; }

    public long? Giaodichid { get; set; }

    public decimal Sotientra { get; set; }

    public DateOnly Ngaytra { get; set; }

    public string? Ghichu { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Giaodich? Giaodich { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;

    public virtual NoVaymuon No { get; set; } = null!;
}
