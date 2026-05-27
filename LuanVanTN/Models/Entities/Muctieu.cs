using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Muctieu
{
    public int Muctieuid { get; set; }

    public int Nguoidungid { get; set; }

    public string Tenmuctieu { get; set; } = null!;

    public string? Mota { get; set; }

    public decimal Sotienmuctieu { get; set; }

    public decimal Sotienhientai { get; set; }

    public int? Taikhoanlienketid { get; set; }

    public DateOnly Ngaybatdau { get; set; }

    public DateOnly? Ngaymuctieu { get; set; }

    public string Loaimuctieu { get; set; } = null!;

    public string Trangthai { get; set; } = null!;

    public DateOnly? Ngayhoanthanh { get; set; }

    public string? Icon { get; set; }

    public string? Mausac { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual ICollection<Napmuctieu> Napmuctieus { get; set; } = new List<Napmuctieu>();

    public virtual Nguoidung Nguoidung { get; set; } = null!;

    public virtual Taikhoan? Taikhoanlienket { get; set; }
}
