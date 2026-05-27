using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Nhantu
{
    public int Nhantuid { get; set; }

    public int Nguoidungid { get; set; }

    public string Tennhantu { get; set; } = null!;

    public DateTime Ngaytao { get; set; }

    public virtual ICollection<GiaodichNhantu> GiaodichNhantus { get; set; } = new List<GiaodichNhantu>();

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
