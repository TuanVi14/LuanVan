using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Taikhoan
{
    public int Taikhoanid { get; set; }

    public int Nguoidungid { get; set; }

    public string Tentaikhoan { get; set; } = null!;

    public string Loaitaikhoan { get; set; } = null!;

    public decimal Sodu { get; set; }

    public decimal Sodubandau { get; set; }

    public decimal? Hanmuctindung { get; set; }

    public short? Ngaysaoke { get; set; }

    public string? Tennganhang { get; set; }

    public string? Sotaikhoan { get; set; }

    public bool Tinhvaotongtai { get; set; }

    public bool Trangthai { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual ICollection<Giaodich> GiaodichTaikhoannhans { get; set; } = new List<Giaodich>();

    public virtual ICollection<Giaodich> GiaodichTaikhoans { get; set; } = new List<Giaodich>();

    public virtual ICollection<Giaodichdinhky> Giaodichdinhkies { get; set; } = new List<Giaodichdinhky>();

    public virtual ICollection<Muctieu> Muctieus { get; set; } = new List<Muctieu>();

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
