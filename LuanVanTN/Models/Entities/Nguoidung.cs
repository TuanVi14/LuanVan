using System;
using System.Collections.Generic;

namespace QuanLyTaiChinhCaNhan.Models.Entities;

public partial class Nguoidung
{
    public int Nguoidungid { get; set; }

    public string Hoten { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Matkhauhash { get; set; }

    public string? Anhdaidien { get; set; }

    public DateOnly? Ngaysinh { get; set; }

    public string? Gioitinh { get; set; }

    public string? Googleid { get; set; }

    public string Vaitro { get; set; } = null!;

    public string Trangthai { get; set; } = null!;

    public DateTime Ngaytao { get; set; }

    public DateTime Ngaycapnhat { get; set; }

    public virtual ICollection<Auditlog> Auditlogs { get; set; } = new List<Auditlog>();

    public virtual Cauhinhnguoidung? Cauhinhnguoidung { get; set; }

    public virtual ICollection<Danhmuc> Danhmucs { get; set; } = new List<Danhmuc>();

    public virtual ICollection<Filedinhkem> Filedinhkems { get; set; } = new List<Filedinhkem>();

    public virtual ICollection<Giaodichdinhky> Giaodichdinhkies { get; set; } = new List<Giaodichdinhky>();

    public virtual ICollection<Giaodich> Giaodiches { get; set; } = new List<Giaodich>();

    public virtual ICollection<Khuyennghiai> Khuyennghiais { get; set; } = new List<Khuyennghiai>();

    public virtual ICollection<Lichsutrano> Lichsutranos { get; set; } = new List<Lichsutrano>();

    public virtual ICollection<Maxacthuc> Maxacthucs { get; set; } = new List<Maxacthuc>();

    public virtual ICollection<Muctieu> Muctieus { get; set; } = new List<Muctieu>();

    public virtual ICollection<Napmuctieu> Napmuctieus { get; set; } = new List<Napmuctieu>();

    public virtual ICollection<Ngansach> Ngansaches { get; set; } = new List<Ngansach>();

    public virtual ICollection<Nhantu> Nhantus { get; set; } = new List<Nhantu>();

    public virtual ICollection<NoVaymuon> NoVaymuons { get; set; } = new List<NoVaymuon>();

    public virtual ICollection<Phiendangnhap> Phiendangnhaps { get; set; } = new List<Phiendangnhap>();

    public virtual ICollection<Taikhoan> Taikhoans { get; set; } = new List<Taikhoan>();

    public virtual ICollection<Thongbao> Thongbaos { get; set; } = new List<Thongbao>();
}
