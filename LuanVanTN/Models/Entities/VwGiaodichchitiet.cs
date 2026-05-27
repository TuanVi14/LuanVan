using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwGiaodichchitiet
{
    public long? Giaodichid { get; set; }

    public int? Nguoidungid { get; set; }

    public string? Hoten { get; set; }

    public string? Loaigiaodich { get; set; }

    public decimal? Sotien { get; set; }

    public DateOnly? Ngaygiaodich { get; set; }

    public TimeOnly? Giogiaodich { get; set; }

    public string? Mota { get; set; }

    public string? Hinhthucthanhtoan { get; set; }

    public string? Nguondulieu { get; set; }

    public string? Vitri { get; set; }

    public string? Tendanhmuc { get; set; }

    public string? Tendanhmuccha { get; set; }

    public string? Tentaikhoan { get; set; }

    public string? Loaitaikhoan { get; set; }

    public string? Tentaikhoannhan { get; set; }

    public string? Danhsachnhantu { get; set; }

    public DateTime? Ngaytao { get; set; }

    public DateTime? Ngaycapnhat { get; set; }
}
