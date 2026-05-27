using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwNgansach
{
    public int? Ngansachid { get; set; }

    public int? Nguoidungid { get; set; }

    public string? Tendanhmuc { get; set; }

    public short? Thang { get; set; }

    public short? Nam { get; set; }

    public decimal? Sotiengioihan { get; set; }

    public decimal? Sotiendachitieu { get; set; }

    public decimal? Sotienconlai { get; set; }

    public decimal? Phantramsudung { get; set; }

    public string? Trangthai { get; set; }
}
