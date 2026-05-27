using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

/// <summary>
/// RAG Bư?c 3: Cache khuy?n ngh? AI + audit trail + feedback. H?t h?n sau 12h
/// </summary>
public partial class Khuyennghiai
{
    public int Khuyennghiid { get; set; }

    public int Nguoidungid { get; set; }

    public string Loaikhuyennghi { get; set; } = null!;

    public string Promptgui { get; set; } = null!;

    /// <summary>
    /// M?ng ChunkID đ? dùng làm ng? c?nh RAG, cho phép trace ngu?n
    /// </summary>
    public List<int>? Tintucthamkhao { get; set; }

    public string? Hososnapshot { get; set; }

    public string Tomtatngan { get; set; } = null!;

    /// <summary>
    /// Disclaimer: Ch? mang tính tham kh?o, KHÔNG ph?i tư v?n tài chính chính th?c
    /// </summary>
    public string Kichbanjson { get; set; } = null!;

    public string? Nhietkett { get; set; }

    public short? Diemruiro { get; set; }

    public string Mohinhllm { get; set; } = null!;

    public int? Sotokendung { get; set; }

    public int? Thoigianxulyms { get; set; }

    public short Phanhoinguoidung { get; set; }

    public string? Ghichuphanhoi { get; set; }

    public string Trangthai { get; set; } = null!;

    public int Solanxem { get; set; }

    public DateTime Ngaytao { get; set; }

    public DateTime Ngayhethan { get; set; }

    public virtual Nguoidung Nguoidung { get; set; } = null!;
}
