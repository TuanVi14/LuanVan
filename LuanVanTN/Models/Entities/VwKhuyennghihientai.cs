using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class VwKhuyennghihientai
{
    public int? Khuyennghiid { get; set; }

    public int? Nguoidungid { get; set; }

    public string? Hoten { get; set; }

    public string? Loaikhuyennghi { get; set; }

    public short? Diemruiro { get; set; }

    public string? Nhietkett { get; set; }

    public string? Tomtatngan { get; set; }

    public string? Kichbanjson { get; set; }

    public DateTime? Ngayhethan { get; set; }

    public int? Solanxem { get; set; }

    public short? Phanhoinguoidung { get; set; }

    public DateTime? Ngaytao { get; set; }

    public decimal? Phutconlai { get; set; }
}
