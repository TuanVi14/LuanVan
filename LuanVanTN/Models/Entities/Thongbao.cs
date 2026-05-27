using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Thongbao
{
    public int Thongbaoid { get; set; }

    public int Nguoidungid { get; set; }

    public string Loaithongbao { get; set; } = null!;

    public string Tieude { get; set; } = null!;

    public string Noidung { get; set; } = null!;

    public string? Loaidoituong { get; set; }

    public int? Doituongid { get; set; }

    public string? Hanhdong { get; set; }

    public bool Dadoc { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
