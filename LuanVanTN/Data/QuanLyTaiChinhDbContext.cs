using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QuanLyTaiChinhCaNhan.Models.Entities;

namespace QuanLyTaiChinhCaNhan.Data;

public partial class QuanLyTaiChinhDbContext : DbContext
{
    public QuanLyTaiChinhDbContext()
    {
    }

    public QuanLyTaiChinhDbContext(DbContextOptions<QuanLyTaiChinhDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Auditlog> Auditlogs { get; set; }

    public virtual DbSet<Cauhinhnguoidung> Cauhinhnguoidungs { get; set; }

    public virtual DbSet<Danhmuc> Danhmucs { get; set; }

    public virtual DbSet<Filedinhkem> Filedinhkems { get; set; }

    public virtual DbSet<Giaodich> Giaodiches { get; set; }

    public virtual DbSet<GiaodichNhantu> GiaodichNhantus { get; set; }

    public virtual DbSet<Giaodichdinhky> Giaodichdinhkies { get; set; }

    public virtual DbSet<Khuyennghiai> Khuyennghiais { get; set; }

    public virtual DbSet<Lichsutrano> Lichsutranos { get; set; }

    public virtual DbSet<Maxacthuc> Maxacthucs { get; set; }

    public virtual DbSet<Muctieu> Muctieus { get; set; }

    public virtual DbSet<Napmuctieu> Napmuctieus { get; set; }

    public virtual DbSet<Ngansach> Ngansaches { get; set; }

    public virtual DbSet<Nguoidung> Nguoidungs { get; set; }

    public virtual DbSet<Nguontin> Nguontins { get; set; }

    public virtual DbSet<Nhantu> Nhantus { get; set; }

    public virtual DbSet<NoVaymuon> NoVaymuons { get; set; }

    public virtual DbSet<Phiendangnhap> Phiendangnhaps { get; set; }

    public virtual DbSet<Taikhoan> Taikhoans { get; set; }

    public virtual DbSet<Thongbao> Thongbaos { get; set; }

    public virtual DbSet<TintucChunk> TintucChunks { get; set; }

    public virtual DbSet<Tintucvimo> Tintucvimos { get; set; }

    public virtual DbSet<VwCocautaisan> VwCocautaisans { get; set; }

    public virtual DbSet<VwDongtientichluy> VwDongtientichluys { get; set; }

    public virtual DbSet<VwGiaodichchitiet> VwGiaodichchitiets { get; set; }

    public virtual DbSet<VwKhuyennghihientai> VwKhuyennghihientais { get; set; }

    public virtual DbSet<VwMuctieu> VwMuctieus { get; set; }

    public virtual DbSet<VwNgansach> VwNgansaches { get; set; }

    public virtual DbSet<VwNo> VwNos { get; set; }

    public virtual DbSet<VwTaisanrong> VwTaisanrongs { get; set; }

    public virtual DbSet<VwThongkeModuleai> VwThongkeModuleais { get; set; }

    public virtual DbSet<VwTintucmoinhat> VwTintucmoinhats { get; set; }

    public virtual DbSet<VwTomtatvimo7ngay> VwTomtatvimo7ngays { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("vi_VN.UTF-8")
            .HasPostgresExtension("vector");

        modelBuilder.Entity<Auditlog>(entity =>
        {
            entity.HasKey(e => e.Auditid).HasName("auditlog_pkey");

            entity.ToTable("auditlog");

            entity.HasIndex(e => new { e.Tenbang, e.Khoachinhid }, "idx_audit_bang");

            entity.HasIndex(e => new { e.Nguoidungid, e.Ngaythaydoi }, "idx_audit_nguoidung").IsDescending(false, true);

            entity.Property(e => e.Auditid).HasColumnName("auditid");
            entity.Property(e => e.Diachiip)
                .HasMaxLength(50)
                .HasColumnName("diachiip");
            entity.Property(e => e.Dulieucu)
                .HasColumnType("jsonb")
                .HasColumnName("dulieucu");
            entity.Property(e => e.Dulieumoi)
                .HasColumnType("jsonb")
                .HasColumnName("dulieumoi");
            entity.Property(e => e.Hanhdong)
                .HasMaxLength(10)
                .HasColumnName("hanhdong");
            entity.Property(e => e.Khoachinhid)
                .HasMaxLength(50)
                .HasColumnName("khoachinhid");
            entity.Property(e => e.Ngaythaydoi)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaythaydoi");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Tenbang)
                .HasMaxLength(50)
                .HasColumnName("tenbang");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Auditlogs)
                .HasForeignKey(d => d.Nguoidungid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_auditlog_nguoidung");
        });

        modelBuilder.Entity<Cauhinhnguoidung>(entity =>
        {
            entity.HasKey(e => e.Cauhinhid).HasName("cauhinhnguoidung_pkey");

            entity.ToTable("cauhinhnguoidung");

            entity.HasIndex(e => e.Nguoidungid, "cauhinhnguoidung_nguoidungid_key").IsUnique();

            entity.Property(e => e.Cauhinhid).HasColumnName("cauhinhid");
            entity.Property(e => e.Batthongbao)
                .HasDefaultValue(true)
                .HasColumnName("batthongbao");
            entity.Property(e => e.Batthongbaoai)
                .HasDefaultValue(true)
                .HasColumnName("batthongbaoai");
            entity.Property(e => e.Giatrimorong)
                .HasDefaultValueSql("'{}'::jsonb")
                .HasColumnType("jsonb")
                .HasColumnName("giatrimorong");
            entity.Property(e => e.Hienthisoduam)
                .HasDefaultValue(true)
                .HasColumnName("hienthisoduam");
            entity.Property(e => e.Ngaybatdauthang)
                .HasDefaultValue((short)1)
                .HasColumnName("ngaybatdauthang");
            entity.Property(e => e.Ngaybatdautuan)
                .HasDefaultValue((short)2)
                .HasColumnName("ngaybatdautuan");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Tudongphanloai)
                .HasDefaultValue(true)
                .HasColumnName("tudongphanloai");

            entity.HasOne(d => d.Nguoidung).WithOne(p => p.Cauhinhnguoidung)
                .HasForeignKey<Cauhinhnguoidung>(d => d.Nguoidungid)
                .HasConstraintName("fk_cauhinh_nguoidung");
        });

        modelBuilder.Entity<Danhmuc>(entity =>
        {
            entity.HasKey(e => e.Danhmucid).HasName("danhmuc_pkey");

            entity.ToTable("danhmuc");

            entity.HasIndex(e => new { e.Nguoidungid, e.Loaidanhmuc }, "idx_danhmuc_loai");

            entity.Property(e => e.Danhmucid).HasColumnName("danhmucid");
            entity.Property(e => e.Danhmucchaid).HasColumnName("danhmucchaid");
            entity.Property(e => e.Loaidanhmuc)
                .HasMaxLength(5)
                .HasColumnName("loaidanhmuc");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Tendanhmuc)
                .HasMaxLength(100)
                .HasColumnName("tendanhmuc");
            entity.Property(e => e.Trangthai)
                .HasDefaultValue(true)
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Danhmuccha).WithMany(p => p.InverseDanhmuccha)
                .HasForeignKey(d => d.Danhmucchaid)
                .HasConstraintName("fk_danhmuc_cha");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Danhmucs)
                .HasForeignKey(d => d.Nguoidungid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_danhmuc_nguoidung");
        });

        modelBuilder.Entity<Filedinhkem>(entity =>
        {
            entity.HasKey(e => e.Fileid).HasName("filedinhkem_pkey");

            entity.ToTable("filedinhkem");

            entity.Property(e => e.Fileid).HasColumnName("fileid");
            entity.Property(e => e.Duongdanluutru)
                .HasMaxLength(500)
                .HasColumnName("duongdanluutru");
            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Isxulyocr)
                .HasDefaultValue(false)
                .HasColumnName("isxulyocr");
            entity.Property(e => e.Kichthuoc).HasColumnName("kichthuoc");
            entity.Property(e => e.Loaifile)
                .HasMaxLength(50)
                .HasColumnName("loaifile");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Tenfile)
                .HasMaxLength(255)
                .HasColumnName("tenfile");
            entity.Property(e => e.Tenfilegoc)
                .HasMaxLength(255)
                .HasColumnName("tenfilegoc");

            entity.HasOne(d => d.Giaodich).WithMany(p => p.Filedinhkems)
                .HasForeignKey(d => d.Giaodichid)
                .HasConstraintName("fk_file_giaodich");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Filedinhkems)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_file_nguoidung");
        });

        modelBuilder.Entity<Giaodich>(entity =>
        {
            entity.HasKey(e => e.Giaodichid).HasName("giaodich_pkey");

            entity.ToTable("giaodich");

            entity.HasIndex(e => e.Magiaodichnganhang, "giaodich_magiaodichnganhang_key").IsUnique();

            entity.HasIndex(e => e.Danhmucid, "idx_gd_danhmuc");

            entity.HasIndex(e => new { e.Nguoidungid, e.Loaigiaodich }, "idx_gd_loaigiaodich");

            entity.HasIndex(e => e.Magiaodichnganhang, "idx_gd_manganhang").HasFilter("(magiaodichnganhang IS NOT NULL)");

            entity.HasIndex(e => new { e.Nguoidungid, e.Ngaygiaodich }, "idx_gd_nguoidung_ngay").IsDescending(false, true);

            entity.HasIndex(e => e.Taikhoanid, "idx_gd_taikhoan");

            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Danhmucid).HasColumnName("danhmucid");
            entity.Property(e => e.Ghichu)
                .HasMaxLength(500)
                .HasColumnName("ghichu");
            entity.Property(e => e.Giogiaodich).HasColumnName("giogiaodich");
            entity.Property(e => e.Hinhthucthanhtoan)
                .HasMaxLength(15)
                .HasColumnName("hinhthucthanhtoan");
            entity.Property(e => e.Loaigiaodich)
                .HasMaxLength(15)
                .HasColumnName("loaigiaodich");
            entity.Property(e => e.Magiaodichnganhang)
                .HasMaxLength(50)
                .HasColumnName("magiaodichnganhang");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaygiaodich)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("ngaygiaodich");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Nguondulieu)
                .HasMaxLength(20)
                .HasColumnName("nguondulieu");
            entity.Property(e => e.Sotien)
                .HasPrecision(18)
                .HasColumnName("sotien");
            entity.Property(e => e.Taikhoanid).HasColumnName("taikhoanid");
            entity.Property(e => e.Taikhoannhanid).HasColumnName("taikhoannhanid");
            entity.Property(e => e.Vitri)
                .HasMaxLength(200)
                .HasColumnName("vitri");

            entity.HasOne(d => d.Danhmuc).WithMany(p => p.Giaodiches)
                .HasForeignKey(d => d.Danhmucid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_giaodich_danhmuc");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Giaodiches)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_giaodich_nguoidung");

            entity.HasOne(d => d.Taikhoan).WithMany(p => p.GiaodichTaikhoans)
                .HasForeignKey(d => d.Taikhoanid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_giaodich_taikhoan");

            entity.HasOne(d => d.Taikhoannhan).WithMany(p => p.GiaodichTaikhoannhans)
                .HasForeignKey(d => d.Taikhoannhanid)
                .HasConstraintName("fk_giaodich_taikhoannhan");
        });

        modelBuilder.Entity<GiaodichNhantu>(entity =>
        {
            entity.HasKey(e => new { e.Giaodichid, e.Nhantuid }).HasName("giaodich_nhantu_pkey");

            entity.ToTable("giaodich_nhantu");

            entity.HasIndex(e => e.Nhantuid, "idx_gdnhantu_nhantu");

            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Nhantuid).HasColumnName("nhantuid");
            entity.Property(e => e.Ngaygan)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaygan");

            entity.HasOne(d => d.Giaodich).WithMany(p => p.GiaodichNhantus)
                .HasForeignKey(d => d.Giaodichid)
                .HasConstraintName("fk_gdnhantu_giaodich");

            entity.HasOne(d => d.Nhantu).WithMany(p => p.GiaodichNhantus)
                .HasForeignKey(d => d.Nhantuid)
                .HasConstraintName("fk_gdnhantu_nhantu");
        });

        modelBuilder.Entity<Giaodichdinhky>(entity =>
        {
            entity.HasKey(e => e.Dinhkyid).HasName("giaodichdinhky_pkey");

            entity.ToTable("giaodichdinhky");

            entity.HasIndex(e => e.Ngaythuchientieptheo, "idx_dinhky_tieptheo").HasFilter("(trangthai = true)");

            entity.Property(e => e.Dinhkyid).HasColumnName("dinhkyid");
            entity.Property(e => e.Chuky)
                .HasMaxLength(15)
                .HasColumnName("chuky");
            entity.Property(e => e.Danhmucid).HasColumnName("danhmucid");
            entity.Property(e => e.Hinhthucthanhtoan)
                .HasMaxLength(15)
                .HasColumnName("hinhthucthanhtoan");
            entity.Property(e => e.Loaigiaodich)
                .HasMaxLength(5)
                .HasColumnName("loaigiaodich");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaybatdau).HasColumnName("ngaybatdau");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngayketthuc).HasColumnName("ngayketthuc");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Ngaythuchientieptheo).HasColumnName("ngaythuchientieptheo");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Solandatao)
                .HasDefaultValue(0)
                .HasColumnName("solandatao");
            entity.Property(e => e.Sotien)
                .HasPrecision(18)
                .HasColumnName("sotien");
            entity.Property(e => e.Taikhoanid).HasColumnName("taikhoanid");
            entity.Property(e => e.Trangthai)
                .HasDefaultValue(true)
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Danhmuc).WithMany(p => p.Giaodichdinhkies)
                .HasForeignKey(d => d.Danhmucid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_dinhky_danhmuc");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Giaodichdinhkies)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_dinhky_nguoidung");

            entity.HasOne(d => d.Taikhoan).WithMany(p => p.Giaodichdinhkies)
                .HasForeignKey(d => d.Taikhoanid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_dinhky_taikhoan");
        });

        modelBuilder.Entity<Khuyennghiai>(entity =>
        {
            entity.HasKey(e => e.Khuyennghiid).HasName("khuyennghiai_pkey");

            entity.ToTable("khuyennghiai", tb => tb.HasComment("RAG Bư?c 3: Cache khuy?n ngh? AI + audit trail + feedback. H?t h?n sau 12h"));

            entity.HasIndex(e => e.Ngayhethan, "idx_khuyennghi_hethan").HasFilter("((trangthai)::text = 'Active'::text)");

            entity.HasIndex(e => new { e.Nguoidungid, e.Ngaytao }, "idx_khuyennghi_user_active")
                .IsDescending(false, true)
                .HasFilter("((trangthai)::text = 'Active'::text)");

            entity.Property(e => e.Khuyennghiid).HasColumnName("khuyennghiid");
            entity.Property(e => e.Diemruiro).HasColumnName("diemruiro");
            entity.Property(e => e.Ghichuphanhoi)
                .HasMaxLength(500)
                .HasColumnName("ghichuphanhoi");
            entity.Property(e => e.Hososnapshot)
                .HasColumnType("jsonb")
                .HasColumnName("hososnapshot");
            entity.Property(e => e.Kichbanjson)
                .HasComment("Disclaimer: Ch? mang tính tham kh?o, KHÔNG ph?i tư v?n tài chính chính th?c")
                .HasColumnType("jsonb")
                .HasColumnName("kichbanjson");
            entity.Property(e => e.Loaikhuyennghi)
                .HasMaxLength(30)
                .HasDefaultValueSql("'CoVanViMo'::character varying")
                .HasColumnName("loaikhuyennghi");
            entity.Property(e => e.Mohinhllm)
                .HasMaxLength(50)
                .HasColumnName("mohinhllm");
            entity.Property(e => e.Ngayhethan)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayhethan");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Nhietkett)
                .HasMaxLength(15)
                .HasColumnName("nhietkett");
            entity.Property(e => e.Phanhoinguoidung)
                .HasDefaultValue((short)0)
                .HasColumnName("phanhoinguoidung");
            entity.Property(e => e.Promptgui).HasColumnName("promptgui");
            entity.Property(e => e.Solanxem)
                .HasDefaultValue(0)
                .HasColumnName("solanxem");
            entity.Property(e => e.Sotokendung).HasColumnName("sotokendung");
            entity.Property(e => e.Thoigianxulyms).HasColumnName("thoigianxulyms");
            entity.Property(e => e.Tintucthamkhao)
                .HasComment("M?ng ChunkID đ? dùng làm ng? c?nh RAG, cho phép trace ngu?n")
                .HasColumnName("tintucthamkhao");
            entity.Property(e => e.Tomtatngan)
                .HasMaxLength(500)
                .HasColumnName("tomtatngan");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(15)
                .HasDefaultValueSql("'Active'::character varying")
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Khuyennghiais)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_khuyennghi_nguoidung");
        });

        modelBuilder.Entity<Lichsutrano>(entity =>
        {
            entity.HasKey(e => e.Lichsutranoid).HasName("lichsutrano_pkey");

            entity.ToTable("lichsutrano");

            entity.Property(e => e.Lichsutranoid).HasColumnName("lichsutranoid");
            entity.Property(e => e.Ghichu)
                .HasMaxLength(300)
                .HasColumnName("ghichu");
            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Ngaytra)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("ngaytra");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Noid).HasColumnName("noid");
            entity.Property(e => e.Sotientra)
                .HasPrecision(18)
                .HasColumnName("sotientra");

            entity.HasOne(d => d.Giaodich).WithMany(p => p.Lichsutranos)
                .HasForeignKey(d => d.Giaodichid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_trano_giaodich");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Lichsutranos)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_trano_nguoidung");

            entity.HasOne(d => d.No).WithMany(p => p.Lichsutranos)
                .HasForeignKey(d => d.Noid)
                .HasConstraintName("fk_trano_no");
        });

        modelBuilder.Entity<Maxacthuc>(entity =>
        {
            entity.HasKey(e => e.Maxacthucid).HasName("maxacthuc_pkey");

            entity.ToTable("maxacthuc");

            entity.HasIndex(e => new { e.Nguoidungid, e.Loaima, e.Dasudung }, "idx_maxacthuc_otp");

            entity.Property(e => e.Maxacthucid).HasColumnName("maxacthucid");
            entity.Property(e => e.Dasudung)
                .HasDefaultValue(false)
                .HasColumnName("dasudung");
            entity.Property(e => e.Diachiip)
                .HasMaxLength(50)
                .HasColumnName("diachiip");
            entity.Property(e => e.Loaima)
                .HasMaxLength(20)
                .HasColumnName("loaima");
            entity.Property(e => e.Maotp)
                .HasMaxLength(10)
                .HasColumnName("maotp");
            entity.Property(e => e.Ngayhethan)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayhethan");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Solanthusai)
                .HasDefaultValue((short)0)
                .HasColumnName("solanthusai");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Maxacthucs)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_maxacthuc_nguoidung");
        });

        modelBuilder.Entity<Muctieu>(entity =>
        {
            entity.HasKey(e => e.Muctieuid).HasName("muctieu_pkey");

            entity.ToTable("muctieu");

            entity.HasIndex(e => new { e.Nguoidungid, e.Trangthai }, "idx_muctieu_trangthai");

            entity.Property(e => e.Muctieuid).HasColumnName("muctieuid");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasColumnName("icon");
            entity.Property(e => e.Loaimuctieu)
                .HasMaxLength(15)
                .HasDefaultValueSql("'TietKiem'::character varying")
                .HasColumnName("loaimuctieu");
            entity.Property(e => e.Mausac)
                .HasMaxLength(10)
                .HasColumnName("mausac");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaybatdau)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("ngaybatdau");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngayhoanthanh).HasColumnName("ngayhoanthanh");
            entity.Property(e => e.Ngaymuctieu).HasColumnName("ngaymuctieu");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Sotienhientai)
                .HasPrecision(18)
                .HasColumnName("sotienhientai");
            entity.Property(e => e.Sotienmuctieu)
                .HasPrecision(18)
                .HasColumnName("sotienmuctieu");
            entity.Property(e => e.Taikhoanlienketid).HasColumnName("taikhoanlienketid");
            entity.Property(e => e.Tenmuctieu)
                .HasMaxLength(200)
                .HasColumnName("tenmuctieu");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(15)
                .HasDefaultValueSql("'DangThucHien'::character varying")
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Muctieus)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_muctieu_nguoidung");

            entity.HasOne(d => d.Taikhoanlienket).WithMany(p => p.Muctieus)
                .HasForeignKey(d => d.Taikhoanlienketid)
                .HasConstraintName("fk_muctieu_taikhoan");
        });

        modelBuilder.Entity<Napmuctieu>(entity =>
        {
            entity.HasKey(e => e.Napmuctieuid).HasName("napmuctieu_pkey");

            entity.ToTable("napmuctieu");

            entity.Property(e => e.Napmuctieuid).HasColumnName("napmuctieuid");
            entity.Property(e => e.Ghichu)
                .HasMaxLength(300)
                .HasColumnName("ghichu");
            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Muctieuid).HasColumnName("muctieuid");
            entity.Property(e => e.Ngaynap)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("ngaynap");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Sotien)
                .HasPrecision(18)
                .HasColumnName("sotien");

            entity.HasOne(d => d.Giaodich).WithMany(p => p.Napmuctieus)
                .HasForeignKey(d => d.Giaodichid)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_napmuctieu_giaodich");

            entity.HasOne(d => d.Muctieu).WithMany(p => p.Napmuctieus)
                .HasForeignKey(d => d.Muctieuid)
                .HasConstraintName("fk_napmuctieu_muctieu");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Napmuctieus)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_napmuctieu_nguoidung");
        });

        modelBuilder.Entity<Ngansach>(entity =>
        {
            entity.HasKey(e => e.Ngansachid).HasName("ngansach_pkey");

            entity.ToTable("ngansach");

            entity.HasIndex(e => new { e.Nguoidungid, e.Nam, e.Thang }, "idx_ns_thangnam");

            entity.HasIndex(e => new { e.Nguoidungid, e.Danhmucid, e.Thang, e.Nam }, "uq_ngansach").IsUnique();

            entity.Property(e => e.Ngansachid).HasColumnName("ngansachid");
            entity.Property(e => e.Canhbao100)
                .HasDefaultValue(false)
                .HasColumnName("canhbao100");
            entity.Property(e => e.Canhbao80)
                .HasDefaultValue(false)
                .HasColumnName("canhbao80");
            entity.Property(e => e.Danhmucid).HasColumnName("danhmucid");
            entity.Property(e => e.Ghichu)
                .HasMaxLength(300)
                .HasColumnName("ghichu");
            entity.Property(e => e.Nam).HasColumnName("nam");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Sotiendachitieu)
                .HasPrecision(18)
                .HasColumnName("sotiendachitieu");
            entity.Property(e => e.Sotiengioihan)
                .HasPrecision(18)
                .HasColumnName("sotiengioihan");
            entity.Property(e => e.Thang).HasColumnName("thang");

            entity.HasOne(d => d.Danhmuc).WithMany(p => p.Ngansaches)
                .HasForeignKey(d => d.Danhmucid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ngansach_danhmuc");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Ngansaches)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_ngansach_nguoidung");
        });

        modelBuilder.Entity<Nguoidung>(entity =>
        {
            entity.HasKey(e => e.Nguoidungid).HasName("nguoidung_pkey");

            entity.ToTable("nguoidung");

            entity.HasIndex(e => e.Email, "nguoidung_email_key").IsUnique();

            entity.HasIndex(e => e.Googleid, "nguoidung_googleid_key").IsUnique();

            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Anhdaidien)
                .HasMaxLength(500)
                .HasColumnName("anhdaidien");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.Gioitinh)
                .HasMaxLength(10)
                .HasColumnName("gioitinh");
            entity.Property(e => e.Googleid)
                .HasMaxLength(100)
                .HasColumnName("googleid");
            entity.Property(e => e.Hoten)
                .HasMaxLength(100)
                .HasColumnName("hoten");
            entity.Property(e => e.Matkhauhash)
                .HasMaxLength(255)
                .HasColumnName("matkhauhash");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaysinh).HasColumnName("ngaysinh");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(10)
                .HasDefaultValueSql("'Active'::character varying")
                .HasColumnName("trangthai");
            entity.Property(e => e.Vaitro)
                .HasMaxLength(10)
                .HasDefaultValueSql("'User'::character varying")
                .HasColumnName("vaitro");
        });

        modelBuilder.Entity<Nguontin>(entity =>
        {
            entity.HasKey(e => e.Nguontinid).HasName("nguontin_pkey");

            entity.ToTable("nguontin", tb => tb.HasComment("Danh m?c ngu?n tin v? mô v?i đ? tin c?y có ki?m soát"));

            entity.HasIndex(e => new { e.Kichhoat, e.Dotincay }, "idx_nguontin_kichhoat")
                .IsDescending(false, true)
                .HasFilter("(kichhoat = true)");

            entity.HasIndex(e => e.Tennguon, "nguontin_tennguon_key").IsUnique();

            entity.Property(e => e.Nguontinid).HasColumnName("nguontinid");
            entity.Property(e => e.Dotincay)
                .HasDefaultValue((short)5)
                .HasComment("1-10: dùng làm tr?ng s? x?p h?ng khi retrieval")
                .HasColumnName("dotincay");
            entity.Property(e => e.Kichhoat)
                .HasDefaultValue(true)
                .HasColumnName("kichhoat");
            entity.Property(e => e.Loainguon)
                .HasMaxLength(20)
                .HasColumnName("loainguon");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Tennguon)
                .HasMaxLength(100)
                .HasColumnName("tennguon");
            entity.Property(e => e.UrlGoc)
                .HasMaxLength(500)
                .HasColumnName("url_goc");
        });

        modelBuilder.Entity<Nhantu>(entity =>
        {
            entity.HasKey(e => e.Nhantuid).HasName("nhantu_pkey");

            entity.ToTable("nhantu");

            entity.HasIndex(e => new { e.Nguoidungid, e.Tennhantu }, "uq_nhantu").IsUnique();

            entity.Property(e => e.Nhantuid).HasColumnName("nhantuid");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Tennhantu)
                .HasMaxLength(50)
                .HasColumnName("tennhantu");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Nhantus)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_nhantu_nguoidung");
        });

        modelBuilder.Entity<NoVaymuon>(entity =>
        {
            entity.HasKey(e => e.Noid).HasName("no_vaymuon_pkey");

            entity.ToTable("no_vaymuon");

            entity.HasIndex(e => e.Ngaydaohan, "idx_no_daohan").HasFilter("((trangthai)::text = ANY ((ARRAY['ChuaTra'::character varying, 'DangTra'::character varying])::text[]))");

            entity.HasIndex(e => new { e.Nguoidungid, e.Trangthai }, "idx_no_trangthai");

            entity.Property(e => e.Noid).HasColumnName("noid");
            entity.Property(e => e.Laisuat)
                .HasPrecision(5, 2)
                .HasColumnName("laisuat");
            entity.Property(e => e.Loaino)
                .HasMaxLength(10)
                .HasColumnName("loaino");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaydaohan).HasColumnName("ngaydaohan");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Ngayvay).HasColumnName("ngayvay");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Sodienthoai)
                .HasMaxLength(20)
                .HasColumnName("sodienthoai");
            entity.Property(e => e.Sotiendatra)
                .HasPrecision(18)
                .HasColumnName("sotiendatra");
            entity.Property(e => e.Sotiengoc)
                .HasPrecision(18)
                .HasColumnName("sotiengoc");
            entity.Property(e => e.Tendoitac)
                .HasMaxLength(100)
                .HasColumnName("tendoitac");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(10)
                .HasDefaultValueSql("'ChuaTra'::character varying")
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.NoVaymuons)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_no_nguoidung");
        });

        modelBuilder.Entity<Phiendangnhap>(entity =>
        {
            entity.HasKey(e => e.Phienid).HasName("phiendangnhap_pkey");

            entity.ToTable("phiendangnhap");

            entity.HasIndex(e => e.Refreshtoken, "phiendangnhap_refreshtoken_key").IsUnique();

            entity.Property(e => e.Phienid).HasColumnName("phienid");
            entity.Property(e => e.Diachiip)
                .HasMaxLength(50)
                .HasColumnName("diachiip");
            entity.Property(e => e.Ngayhethan)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayhethan");
            entity.Property(e => e.Ngayhoatdongcuoi)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayhoatdongcuoi");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Refreshtoken)
                .HasMaxLength(512)
                .HasColumnName("refreshtoken");
            entity.Property(e => e.Thietbi)
                .HasMaxLength(200)
                .HasColumnName("thietbi");
            entity.Property(e => e.Trangthai)
                .HasDefaultValue(true)
                .HasColumnName("trangthai");
            entity.Property(e => e.Trinhduyet)
                .HasMaxLength(100)
                .HasColumnName("trinhduyet");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Phiendangnhaps)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_phien_nguoidung");
        });

        modelBuilder.Entity<Taikhoan>(entity =>
        {
            entity.HasKey(e => e.Taikhoanid).HasName("taikhoan_pkey");

            entity.ToTable("taikhoan");

            entity.Property(e => e.Taikhoanid).HasColumnName("taikhoanid");
            entity.Property(e => e.Hanmuctindung)
                .HasPrecision(18)
                .HasColumnName("hanmuctindung");
            entity.Property(e => e.Loaitaikhoan)
                .HasMaxLength(15)
                .HasColumnName("loaitaikhoan");
            entity.Property(e => e.Ngaycapnhat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaysaoke).HasColumnName("ngaysaoke");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Sodu)
                .HasPrecision(18)
                .HasColumnName("sodu");
            entity.Property(e => e.Sodubandau)
                .HasPrecision(18)
                .HasColumnName("sodubandau");
            entity.Property(e => e.Sotaikhoan)
                .HasMaxLength(30)
                .HasColumnName("sotaikhoan");
            entity.Property(e => e.Tennganhang)
                .HasMaxLength(100)
                .HasColumnName("tennganhang");
            entity.Property(e => e.Tentaikhoan)
                .HasMaxLength(100)
                .HasColumnName("tentaikhoan");
            entity.Property(e => e.Tinhvaotongtai)
                .HasDefaultValue(true)
                .HasColumnName("tinhvaotongtai");
            entity.Property(e => e.Trangthai)
                .HasDefaultValue(true)
                .HasColumnName("trangthai");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Taikhoans)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_taikhoan_nguoidung");
        });

        modelBuilder.Entity<Thongbao>(entity =>
        {
            entity.HasKey(e => e.Thongbaoid).HasName("thongbao_pkey");

            entity.ToTable("thongbao");

            entity.HasIndex(e => new { e.Nguoidungid, e.Dadoc, e.Ngaytao }, "idx_thongbao_chuadoc").IsDescending(false, false, true);

            entity.Property(e => e.Thongbaoid).HasColumnName("thongbaoid");
            entity.Property(e => e.Dadoc)
                .HasDefaultValue(false)
                .HasColumnName("dadoc");
            entity.Property(e => e.Doituongid).HasColumnName("doituongid");
            entity.Property(e => e.Hanhdong)
                .HasMaxLength(200)
                .HasColumnName("hanhdong");
            entity.Property(e => e.Loaidoituong)
                .HasMaxLength(20)
                .HasColumnName("loaidoituong");
            entity.Property(e => e.Loaithongbao)
                .HasMaxLength(25)
                .HasColumnName("loaithongbao");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Noidung)
                .HasMaxLength(1000)
                .HasColumnName("noidung");
            entity.Property(e => e.Tieude)
                .HasMaxLength(200)
                .HasColumnName("tieude");

            entity.HasOne(d => d.Nguoidung).WithMany(p => p.Thongbaos)
                .HasForeignKey(d => d.Nguoidungid)
                .HasConstraintName("fk_thongbao_nguoidung");
        });

        modelBuilder.Entity<TintucChunk>(entity =>
        {
            entity.HasKey(e => e.Chunkid).HasName("tintuc_chunk_pkey");

            entity.ToTable("tintuc_chunk", tb => tb.HasComment("RAG Bư?c 2: Đo?n văn nh? + vector ng? ngh?a, ph?c v? semantic search"));

            entity.HasIndex(e => new { e.Tintucid, e.Thutu }, "idx_chunk_tintuc");

            entity.HasIndex(e => new { e.Tintucid, e.Thutu }, "uq_chunk_tintuc_thutu").IsUnique();

            entity.Property(e => e.Chunkid).HasColumnName("chunkid");
            entity.Property(e => e.Ngaytao)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Noidungchunk).HasColumnName("noidungchunk");
            entity.Property(e => e.Sotoken).HasColumnName("sotoken");
            entity.Property(e => e.Thutu).HasColumnName("thutu");
            entity.Property(e => e.Tintucid).HasColumnName("tintucid");

            entity.HasOne(d => d.Tintuc).WithMany(p => p.TintucChunks)
                .HasForeignKey(d => d.Tintucid)
                .HasConstraintName("fk_chunk_tintuc");
        });

        modelBuilder.Entity<Tintucvimo>(entity =>
        {
            entity.HasKey(e => e.Tintucid).HasName("tintucvimo_pkey");

            entity.ToTable("tintucvimo", tb => tb.HasComment("RAG Bư?c 1: Metadata bài vi?t thu th?p t? đ?ng, ch? chia chunk & embed"));

            entity.HasIndex(e => new { e.Daxuly, e.Ngaythuthap }, "idx_tintuc_chuaxuly").HasFilter("(daxuly = false)");

            entity.HasIndex(e => new { e.Nguontinid, e.Ngayxuatban }, "idx_tintuc_nguon_ngay").IsDescending(false, true);

            entity.HasIndex(e => new { e.Phanloai, e.Ngayxuatban }, "idx_tintuc_phanloai_ngay").IsDescending(false, true);

            entity.HasIndex(e => new { e.Mucdotacdong, e.Ngayxuatban }, "idx_tintuc_tacdong")
                .IsDescending(false, true)
                .HasFilter("((mucdotacdong)::text = ANY ((ARRAY['Cao'::character varying, 'RatCao'::character varying])::text[]))");

            entity.HasIndex(e => e.Url, "tintucvimo_url_key").IsUnique();

            entity.Property(e => e.Tintucid).HasColumnName("tintucid");
            entity.Property(e => e.Daxuly)
                .HasDefaultValue(false)
                .HasColumnName("daxuly");
            entity.Property(e => e.Diemcamxuc)
                .HasComment("Sentiment thang -5..+5: -5=c?c k? bi quan, 0=trung l?p, +5=c?c k? l?c quan")
                .HasColumnName("diemcamxuc");
            entity.Property(e => e.Mucdotacdong)
                .HasMaxLength(10)
                .HasColumnName("mucdotacdong");
            entity.Property(e => e.Ngaythuthap)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaythuthap");
            entity.Property(e => e.Ngayxuatban)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayxuatban");
            entity.Property(e => e.Ngayxuly)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayxuly");
            entity.Property(e => e.Nguontinid).HasColumnName("nguontinid");
            entity.Property(e => e.Noidungday).HasColumnName("noidungday");
            entity.Property(e => e.Phanloai)
                .HasMaxLength(20)
                .HasColumnName("phanloai");
            entity.Property(e => e.Tieude)
                .HasMaxLength(500)
                .HasColumnName("tieude");
            entity.Property(e => e.Tomtatai).HasColumnName("tomtatai");
            entity.Property(e => e.Tukhoachinh)
                .HasMaxLength(500)
                .HasColumnName("tukhoachinh");
            entity.Property(e => e.Url)
                .HasMaxLength(1000)
                .HasColumnName("url");

            entity.HasOne(d => d.Nguontin).WithMany(p => p.Tintucvimos)
                .HasForeignKey(d => d.Nguontinid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_tintuc_nguontin");
        });

        modelBuilder.Entity<VwCocautaisan>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_cocautaisan");

            entity.Property(e => e.Loaitaikhoan)
                .HasMaxLength(15)
                .HasColumnName("loaitaikhoan");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Nhomruiro).HasColumnName("nhomruiro");
            entity.Property(e => e.Sotaikhoan).HasColumnName("sotaikhoan");
            entity.Property(e => e.Tongsodu).HasColumnName("tongsodu");
            entity.Property(e => e.Tytrongphantram).HasColumnName("tytrongphantram");
        });

        modelBuilder.Entity<VwDongtientichluy>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_dongtientichluy");

            entity.Property(e => e.Dongtienngay).HasColumnName("dongtienngay");
            entity.Property(e => e.Nam).HasColumnName("nam");
            entity.Property(e => e.Ngaygiaodich).HasColumnName("ngaygiaodich");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Thang).HasColumnName("thang");
            entity.Property(e => e.Tichluy).HasColumnName("tichluy");
        });

        modelBuilder.Entity<VwGiaodichchitiet>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_giaodichchitiet");

            entity.Property(e => e.Danhsachnhantu).HasColumnName("danhsachnhantu");
            entity.Property(e => e.Giaodichid).HasColumnName("giaodichid");
            entity.Property(e => e.Giogiaodich).HasColumnName("giogiaodich");
            entity.Property(e => e.Hinhthucthanhtoan)
                .HasMaxLength(15)
                .HasColumnName("hinhthucthanhtoan");
            entity.Property(e => e.Hoten)
                .HasMaxLength(100)
                .HasColumnName("hoten");
            entity.Property(e => e.Loaigiaodich)
                .HasMaxLength(15)
                .HasColumnName("loaigiaodich");
            entity.Property(e => e.Loaitaikhoan)
                .HasMaxLength(15)
                .HasColumnName("loaitaikhoan");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaycapnhat)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaycapnhat");
            entity.Property(e => e.Ngaygiaodich).HasColumnName("ngaygiaodich");
            entity.Property(e => e.Ngaytao)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Nguondulieu)
                .HasMaxLength(20)
                .HasColumnName("nguondulieu");
            entity.Property(e => e.Sotien)
                .HasPrecision(18)
                .HasColumnName("sotien");
            entity.Property(e => e.Tendanhmuc)
                .HasMaxLength(100)
                .HasColumnName("tendanhmuc");
            entity.Property(e => e.Tendanhmuccha)
                .HasMaxLength(100)
                .HasColumnName("tendanhmuccha");
            entity.Property(e => e.Tentaikhoan)
                .HasMaxLength(100)
                .HasColumnName("tentaikhoan");
            entity.Property(e => e.Tentaikhoannhan)
                .HasMaxLength(100)
                .HasColumnName("tentaikhoannhan");
            entity.Property(e => e.Vitri)
                .HasMaxLength(200)
                .HasColumnName("vitri");
        });

        modelBuilder.Entity<VwKhuyennghihientai>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_khuyennghihientai");

            entity.Property(e => e.Diemruiro).HasColumnName("diemruiro");
            entity.Property(e => e.Hoten)
                .HasMaxLength(100)
                .HasColumnName("hoten");
            entity.Property(e => e.Khuyennghiid).HasColumnName("khuyennghiid");
            entity.Property(e => e.Kichbanjson)
                .HasColumnType("jsonb")
                .HasColumnName("kichbanjson");
            entity.Property(e => e.Loaikhuyennghi)
                .HasMaxLength(30)
                .HasColumnName("loaikhuyennghi");
            entity.Property(e => e.Ngayhethan)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayhethan");
            entity.Property(e => e.Ngaytao)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngaytao");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Nhietkett)
                .HasMaxLength(15)
                .HasColumnName("nhietkett");
            entity.Property(e => e.Phanhoinguoidung).HasColumnName("phanhoinguoidung");
            entity.Property(e => e.Phutconlai).HasColumnName("phutconlai");
            entity.Property(e => e.Solanxem).HasColumnName("solanxem");
            entity.Property(e => e.Tomtatngan)
                .HasMaxLength(500)
                .HasColumnName("tomtatngan");
        });

        modelBuilder.Entity<VwMuctieu>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_muctieu");

            entity.Property(e => e.Cantietkiemmoithang).HasColumnName("cantietkiemmoithang");
            entity.Property(e => e.Conthieu).HasColumnName("conthieu");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasColumnName("icon");
            entity.Property(e => e.Loaimuctieu)
                .HasMaxLength(15)
                .HasColumnName("loaimuctieu");
            entity.Property(e => e.Mausac)
                .HasMaxLength(10)
                .HasColumnName("mausac");
            entity.Property(e => e.Muctieuid).HasColumnName("muctieuid");
            entity.Property(e => e.Ngayhoanthanh).HasColumnName("ngayhoanthanh");
            entity.Property(e => e.Ngaymuctieu).HasColumnName("ngaymuctieu");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Phantramhoanthanh)
                .HasPrecision(5, 1)
                .HasColumnName("phantramhoanthanh");
            entity.Property(e => e.Songaycon).HasColumnName("songaycon");
            entity.Property(e => e.Sotienhientai)
                .HasPrecision(18)
                .HasColumnName("sotienhientai");
            entity.Property(e => e.Sotienmuctieu)
                .HasPrecision(18)
                .HasColumnName("sotienmuctieu");
            entity.Property(e => e.Tenmuctieu)
                .HasMaxLength(200)
                .HasColumnName("tenmuctieu");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(15)
                .HasColumnName("trangthai");
        });

        modelBuilder.Entity<VwNgansach>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_ngansach");

            entity.Property(e => e.Nam).HasColumnName("nam");
            entity.Property(e => e.Ngansachid).HasColumnName("ngansachid");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Phantramsudung)
                .HasPrecision(5, 1)
                .HasColumnName("phantramsudung");
            entity.Property(e => e.Sotienconlai).HasColumnName("sotienconlai");
            entity.Property(e => e.Sotiendachitieu)
                .HasPrecision(18)
                .HasColumnName("sotiendachitieu");
            entity.Property(e => e.Sotiengioihan)
                .HasPrecision(18)
                .HasColumnName("sotiengioihan");
            entity.Property(e => e.Tendanhmuc)
                .HasMaxLength(100)
                .HasColumnName("tendanhmuc");
            entity.Property(e => e.Thang).HasColumnName("thang");
            entity.Property(e => e.Trangthai).HasColumnName("trangthai");
        });

        modelBuilder.Entity<VwNo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_no");

            entity.Property(e => e.Conlai).HasColumnName("conlai");
            entity.Property(e => e.Isquahan).HasColumnName("isquahan");
            entity.Property(e => e.Laisuat)
                .HasPrecision(5, 2)
                .HasColumnName("laisuat");
            entity.Property(e => e.Loaino)
                .HasMaxLength(10)
                .HasColumnName("loaino");
            entity.Property(e => e.Mota)
                .HasMaxLength(500)
                .HasColumnName("mota");
            entity.Property(e => e.Ngaydaohan).HasColumnName("ngaydaohan");
            entity.Property(e => e.Ngayvay).HasColumnName("ngayvay");
            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Noid).HasColumnName("noid");
            entity.Property(e => e.Phantramdatra)
                .HasPrecision(5, 1)
                .HasColumnName("phantramdatra");
            entity.Property(e => e.Sodienthoai)
                .HasMaxLength(20)
                .HasColumnName("sodienthoai");
            entity.Property(e => e.Sotiendatra)
                .HasPrecision(18)
                .HasColumnName("sotiendatra");
            entity.Property(e => e.Sotiengoc)
                .HasPrecision(18)
                .HasColumnName("sotiengoc");
            entity.Property(e => e.Tendoitac)
                .HasMaxLength(100)
                .HasColumnName("tendoitac");
            entity.Property(e => e.Trangthai)
                .HasMaxLength(10)
                .HasColumnName("trangthai");
        });

        modelBuilder.Entity<VwTaisanrong>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_taisanrong");

            entity.Property(e => e.Nguoidungid).HasColumnName("nguoidungid");
            entity.Property(e => e.Taisanrong).HasColumnName("taisanrong");
            entity.Property(e => e.Tongno).HasColumnName("tongno");
            entity.Property(e => e.Tongtaisan).HasColumnName("tongtaisan");
        });

        modelBuilder.Entity<VwThongkeModuleai>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_thongke_moduleai");

            entity.Property(e => e.Loaikhuyennghi)
                .HasMaxLength(30)
                .HasColumnName("loaikhuyennghi");
            entity.Property(e => e.Mohinhllm)
                .HasMaxLength(50)
                .HasColumnName("mohinhllm");
            entity.Property(e => e.Ngay).HasColumnName("ngay");
            entity.Property(e => e.Solangoi).HasColumnName("solangoi");
            entity.Property(e => e.Soluotkhongthich).HasColumnName("soluotkhongthich");
            entity.Property(e => e.Soluotthich).HasColumnName("soluotthich");
            entity.Property(e => e.Thoigiantbms).HasColumnName("thoigiantbms");
            entity.Property(e => e.Tongtoken).HasColumnName("tongtoken");
            entity.Property(e => e.Tylehailong).HasColumnName("tylehailong");
        });

        modelBuilder.Entity<VwTintucmoinhat>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_tintucmoinhat");

            entity.Property(e => e.Diemcamxuc).HasColumnName("diemcamxuc");
            entity.Property(e => e.Dotincay).HasColumnName("dotincay");
            entity.Property(e => e.Mucdotacdong)
                .HasMaxLength(10)
                .HasColumnName("mucdotacdong");
            entity.Property(e => e.Ngayxuatban)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("ngayxuatban");
            entity.Property(e => e.Nhannhietke).HasColumnName("nhannhietke");
            entity.Property(e => e.Phanloai)
                .HasMaxLength(20)
                .HasColumnName("phanloai");
            entity.Property(e => e.Tennguon)
                .HasMaxLength(100)
                .HasColumnName("tennguon");
            entity.Property(e => e.Tieude)
                .HasMaxLength(500)
                .HasColumnName("tieude");
            entity.Property(e => e.Tintucid).HasColumnName("tintucid");
            entity.Property(e => e.Tomtatsach).HasColumnName("tomtatsach");
            entity.Property(e => e.Url)
                .HasMaxLength(1000)
                .HasColumnName("url");
        });

        modelBuilder.Entity<VwTomtatvimo7ngay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_tomtatvimo_7ngay");

            entity.Property(e => e.Diemcamxuctb).HasColumnName("diemcamxuctb");
            entity.Property(e => e.Phanloai)
                .HasMaxLength(20)
                .HasColumnName("phanloai");
            entity.Property(e => e.Sotin).HasColumnName("sotin");
            entity.Property(e => e.Sotintacdongcao).HasColumnName("sotintacdongcao");
            entity.Property(e => e.Tinmoinhat)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("tinmoinhat");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
