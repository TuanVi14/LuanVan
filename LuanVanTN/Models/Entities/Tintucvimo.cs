using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

/// <summary>
/// RAG Bư?c 1: Metadata bài vi?t thu th?p t? đ?ng, ch? chia chunk &amp; embed
/// </summary>
public partial class Tintucvimo
{
    public int Tintucid { get; set; }

    public int Nguontinid { get; set; }

    public string Tieude { get; set; } = null!;

    public string Noidungday { get; set; } = null!;

    public string? Tomtatai { get; set; }

    public string Url { get; set; } = null!;

    public string Phanloai { get; set; } = null!;

    /// <summary>
    /// Sentiment thang -5..+5: -5=c?c k? bi quan, 0=trung l?p, +5=c?c k? l?c quan
    /// </summary>
    public short? Diemcamxuc { get; set; }

    public string? Mucdotacdong { get; set; }

    public string? Tukhoachinh { get; set; }

    public DateTime Ngayxuatban { get; set; }

    public DateTime Ngaythuthap { get; set; }

    public bool Daxuly { get; set; }

    public DateTime? Ngayxuly { get; set; }

    public virtual Nguontin Nguontin { get; set; } = null!;

    public virtual ICollection<TintucChunk> TintucChunks { get; set; } = new List<TintucChunk>();
}
