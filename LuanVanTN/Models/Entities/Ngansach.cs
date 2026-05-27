using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Ngansach
{
    public int Ngansachid { get; set; }

    public int Nguoidungid { get; set; }

    public int Danhmucid { get; set; }

    public decimal Sotiengioihan { get; set; }

    public short Thang { get; set; }

    public short Nam { get; set; }

    public decimal Sotiendachitieu { get; set; }

    public bool Canhbao80 { get; set; }

    public bool Canhbao100 { get; set; }

    public string? Ghichu { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual Danhmuc Danhmuc { get; set; } = null!;

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
