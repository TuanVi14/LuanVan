using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Giaodich
{
    public long Giaodichid { get; set; }

    public int Nguoidungid { get; set; }

    public int Taikhoanid { get; set; }

    public int Danhmucid { get; set; }

    public string Loaigiaodich { get; set; } = null!;

    public int? Taikhoannhanid { get; set; }

    public decimal Sotien { get; set; }

    public DateOnly Ngaygiaodich { get; set; }

    public TimeOnly? Giogiaodich { get; set; }

    public string? Mota { get; set; }

    public string? Hinhthucthanhtoan { get; set; }

    public string? Vitri { get; set; }

    public string? Nguondulieu { get; set; }

    public string? Magiaodichnganhang { get; set; }

    public string? Ghichu { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual Danhmuc Danhmuc { get; set; } = null!;

    public virtual ICollection<Filedinhkem> Filedinhkems { get; set; } = new List<Filedinhkem>();

    public virtual ICollection<GiaodichNhantu> GiaodichNhantus { get; set; } = new List<GiaodichNhantu>();

    public virtual ICollection<Lichsutrano> Lichsutranos { get; set; } = new List<Lichsutrano>();

    public virtual ICollection<Napmuctieu> Napmuctieus { get; set; } = new List<Napmuctieu>();

    public virtual Nguoidung Nguoidung { get; set; } = null!;

    public virtual Taikhoan Taikhoan { get; set; } = null!;

    public virtual Taikhoan? Taikhoannhan { get; set; }
}
