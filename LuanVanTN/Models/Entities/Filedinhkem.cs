using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Filedinhkem
{
    public int Fileid { get; set; }

    public long Giaodichid { get; set; }

    public int Nguoidungid { get; set; }

    public string Tenfile { get; set; } = null!;

    public string Tenfilegoc { get; set; } = null!;

    public string Loaifile { get; set; } = null!;

    public int Kichthuoc { get; set; }

    public string Duongdanluutru { get; set; } = null!;

    public bool Isxulyocr { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Giaodich Giaodich { get; set; } = null!;

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
