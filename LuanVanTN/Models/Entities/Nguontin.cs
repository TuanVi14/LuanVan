using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

/// <summary>
/// Danh m?c ngu?n tin v? mô v?i đ? tin c?y có ki?m soát
/// </summary>
public partial class Nguontin
{
    public int Nguontinid { get; set; }

    public string Tennguon { get; set; } = null!;

    public string Loainguon { get; set; } = null!;

    /// <summary>
    /// 1-10: dùng làm tr?ng s? x?p h?ng khi retrieval
    /// </summary>
    public short Dotincay { get; set; }

    public string? UrlGoc { get; set; }

    public string? Mota { get; set; }

    public bool Kichhoat { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual ICollection<Tintucvimo> Tintucvimos { get; set; } = new List<Tintucvimo>();
}
