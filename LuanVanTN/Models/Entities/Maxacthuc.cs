using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Maxacthuc
{
    public int Maxacthucid { get; set; }

    public int Nguoidungid { get; set; }

    public string Loaima { get; set; } = null!;

    public string Maotp { get; set; } = null!;

    public DateTime Ngaytao { get; set; }

    public DateTime Ngayhethan { get; set; }

    public bool Dasudung { get; set; }

    public string? Diachiip { get; set; }

    public short Solanthusai { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
