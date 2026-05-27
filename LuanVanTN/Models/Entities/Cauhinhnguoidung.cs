using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Cauhinhnguoidung
{
    public int Cauhinhid { get; set; }

    public int Nguoidungid { get; set; }

    public short Ngaybatdautuan { get; set; }

    public short Ngaybatdauthang { get; set; }

    public bool Hienthisoduam { get; set; }

    public bool Tudongphanloai { get; set; }

    public bool Batthongbao { get; set; }

    public bool Batthongbaoai { get; set; }

    public string? Giatrimorong { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
