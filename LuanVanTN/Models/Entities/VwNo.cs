using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwNo
{
    public int? Noid { get; set; }

    public int? Nguoidungid { get; set; }

    public string? Loaino { get; set; }

    public string? Tendoitac { get; set; }

    public string? Sodienthoai { get; set; }

    public decimal? Sotiengoc { get; set; }

    public decimal? Sotiendatra { get; set; }

    public decimal? Conlai { get; set; }

    public decimal? Phantramdatra { get; set; }

    public decimal? Laisuat { get; set; }

    public DateOnly? Ngayvay { get; set; }

    public DateOnly? Ngaydaohan { get; set; }

    public bool? Isquahan { get; set; }

    public string? Mota { get; set; }

    public string? Trangthai { get; set; }
}
