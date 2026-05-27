using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class GiaodichNhantu
{
    public long Giaodichid { get; set; }

    public int Nhantuid { get; set; }

    public DateTime Ngaygan { get; set; }

    public virtual Giaodich Giaodich { get; set; } = null!;

    public virtual Nhantu Nhantu { get; set; } = null!;
}
