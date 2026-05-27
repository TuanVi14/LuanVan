using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

/// <summary>
/// RAG Bư?c 2: Đo?n văn nh? + vector ng? ngh?a, ph?c v? semantic search
/// </summary>
public partial class TintucChunk
{
    public int Chunkid { get; set; }

    public int Tintucid { get; set; }

    public short Thutu { get; set; }

    public string Noidungchunk { get; set; } = null!;

    public short Sotoken { get; set; }

    public DateTime Ngaytao { get; set; }

    public virtual Tintucvimo Tintuc { get; set; } = null!;
}
