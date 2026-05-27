using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwMuctieu
{
    public int? Muctieuid { get; set; }

    public int? Nguoidungid { get; set; }

    public string? Tenmuctieu { get; set; }

    public string? Loaimuctieu { get; set; }

    public string? Icon { get; set; }

    public string? Mausac { get; set; }

    public decimal? Sotienmuctieu { get; set; }

    public decimal? Sotienhientai { get; set; }

    public decimal? Conthieu { get; set; }

    public decimal? Phantramhoanthanh { get; set; }

    public DateOnly? Ngaymuctieu { get; set; }

    public int? Songaycon { get; set; }

    public decimal? Cantietkiemmoithang { get; set; }

    public string? Trangthai { get; set; }

    public DateOnly? Ngayhoanthanh { get; set; }
}
