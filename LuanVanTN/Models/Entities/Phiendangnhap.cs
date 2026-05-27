using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Phiendangnhap
{
    public int Phienid { get; set; }

    public int Nguoidungid { get; set; }

    public string Refreshtoken { get; set; } = null!;

    public string? Thietbi { get; set; }

    public string? Trinhduyet { get; set; }

    public string? Diachiip { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngayhethan { get; set; }

    public DateTime Ngayhoatdongcuoi { get; set; }

    public bool Trangthai { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
