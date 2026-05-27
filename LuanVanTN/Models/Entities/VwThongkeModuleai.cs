using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwThongkeModuleai
{
    public DateOnly? Ngay { get; set; }

    public string? Loaikhuyennghi { get; set; }

    public string? Mohinhllm { get; set; }

    public long? Solangoi { get; set; }

    public long? Tongtoken { get; set; }

    public decimal? Thoigiantbms { get; set; }

    public long? Soluotthich { get; set; }

    public long? Soluotkhongthich { get; set; }

    public decimal? Tylehailong { get; set; }
}
