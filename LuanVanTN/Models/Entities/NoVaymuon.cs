using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class NoVaymuon
{
    public int Noid { get; set; }

    public int Nguoidungid { get; set; }

    public string Loaino { get; set; } = null!;

    public string Tendoitac { get; set; } = null!;

    public string? Sodienthoai { get; set; }

    public decimal Sotiengoc { get; set; }

    public decimal Laisuat { get; set; }

    public DateOnly Ngayvay { get; set; }

    public DateOnly? Ngaydaohan { get; set; }

    public decimal Sotiendatra { get; set; }

    public string? Mota { get; set; }

    public string Trangthai { get; set; } = null!;

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual ICollection<Lichsutrano> Lichsutranos { get; set; } = new List<Lichsutrano>();

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
