using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Danhmuc
{
    public int Danhmucid { get; set; }

    public int? Nguoidungid { get; set; }

    public string Tendanhmuc { get; set; } = null!;

    public string Loaidanhmuc { get; set; } = null!;

    public int? Danhmucchaid { get; set; }

    public bool Trangthai { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Danhmuc? Danhmuccha { get; set; }

    public virtual ICollection<Giaodichdinhky> Giaodichdinhkies { get; set; } = new List<Giaodichdinhky>();

    public virtual ICollection<Giaodich> Giaodiches { get; set; } = new List<Giaodich>();

    public virtual ICollection<Danhmuc> InverseDanhmuccha { get; set; } = new List<Danhmuc>();

    public virtual ICollection<Ngansach> Ngansaches { get; set; } = new List<Ngansach>();

    public virtual Nguoidung? Nguoidung { get; set; }
}
