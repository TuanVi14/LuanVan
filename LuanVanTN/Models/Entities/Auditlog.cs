using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Auditlog
{
    public long Auditid { get; set; }

    public int? Nguoidungid { get; set; }

    public string Tenbang { get; set; } = null!;

    public string Khoachinhid { get; set; } = null!;

    public string Hanhdong { get; set; } = null!;

    public string? Dulieucu { get; set; }

    public string? Dulieumoi { get; set; }

    public string? Diachiip { get; set; }

    public DateTime Ngaythaydoi { get; set; }

    public virtual Nguoidung? Nguoidung { get; set; }
}
