using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Giaodichdinhky
{
    public int Dinhkyid { get; set; }

    public int Nguoidungid { get; set; }

    public int Taikhoanid { get; set; }

    public int Danhmucid { get; set; }

    public string Loaigiaodich { get; set; } = null!;

    public decimal Sotien { get; set; }

    public string? Mota { get; set; }

    public string? Hinhthucthanhtoan { get; set; }

    public string Chuky { get; set; } = null!;

    public DateOnly Ngaybatdau { get; set; }

    public DateOnly? Ngayketthuc { get; set; }

    public DateOnly? Ngaythuchientieptheo { get; set; }

    public int Solandatao { get; set; }

    public bool Trangthai { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual Danhmuc Danhmuc { get; set; } = null!;

    public virtual Nguoidung Nguoidung { get; set; } = null!;

    public virtual Taikhoan Taikhoan { get; set; } = null!;
}
