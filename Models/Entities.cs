using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DOAN_CLOUND.Models
{
    // Giữ nguyên tên bảng, tên cột của bản gốc (WebCafe.dbml)
    [Table("USERS")]
    public class USER
    {
        [Key] public int ID { get; set; }
        [StringLength(100)] public string HOTEN { get; set; }
        [StringLength(100)] public string CHUCVU { get; set; }
        public int? MANV_QUANLY { get; set; }
        [Column(TypeName = "date")] public DateTime? NGAYSINH { get; set; }
        [StringLength(10)] public string GIOITINH { get; set; }
        [StringLength(20)] public string CMND { get; set; }
        [StringLength(100)] public string EMAIL { get; set; }
        [StringLength(50)] public string ROLE { get; set; }
        [StringLength(200)] public string DIACHI { get; set; }
        [StringLength(20)] public string SODT { get; set; }
        [StringLength(50)] public string USERNAME { get; set; }
        /// <summary>Mật khẩu đã băm. Bản gốc lưu thẳng chữ thường.</summary>
        [StringLength(200)] public string PASSWORD { get; set; }
    }

    [Table("CATEGORIES")]
    public class CATEGORy
    {
        [Key] public int ID { get; set; }
        [StringLength(100)] public string NAME { get; set; }
    }

    [Table("PRODUCTS")]
    public class PRODUCT
    {
        [Key] public int ID { get; set; }
        [StringLength(100)] public string TENHANG { get; set; }
        [StringLength(50)] public string DVT { get; set; }
        public int? CATE_ID { get; set; }
        [StringLength(300)] public string HINHANH { get; set; }
        public double? GIA { get; set; }
    }

    [Table("ORDERS")]
    public class ORDER
    {
        [Key] public int MAHOADON { get; set; }
        public int? MAKH { get; set; }
        public DateTime? NGAYLAP { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal? TONGGIA { get; set; }
    }

    [Table("ORDER_DETAILS")]
    [PrimaryKey(nameof(MAHOADON), nameof(MASP))]
    public class ORDER_DETAIL
    {
        public int MAHOADON { get; set; }
        public int MASP { get; set; }
        public int? SOLUONG { get; set; }
        [Column(TypeName = "decimal(18,2)")] public decimal? GIA { get; set; }
    }

    [Table("BOOKINGS")]
    public class BOOKING
    {
        [Key] public int ID { get; set; }
        [StringLength(100)] public string HOTEN { get; set; }
        [StringLength(20)] public string SODT { get; set; }
        public DateTime THOIGIAN { get; set; }
        public int SOKHACH { get; set; }
        [StringLength(500)] public string GHICHU { get; set; }
        /// <summary>Tài khoản đã đặt, trống nếu khách không đăng nhập.</summary>
        public int? MAKH { get; set; }
        /// <summary>0 chờ xác nhận, 1 đã xác nhận, 2 đã huỷ</summary>
        public int TRANGTHAI { get; set; }
        public DateTime NGAYTAO { get; set; }
    }

    [Table("CONTACTS")]
    public class CONTACT
    {
        [Key] public int ID { get; set; }
        [StringLength(100)] public string HOTEN { get; set; }
        [StringLength(100)] public string EMAIL { get; set; }
        [StringLength(200)] public string TIEUDE { get; set; }
        [StringLength(2000)] public string NOIDUNG { get; set; }
        public DateTime NGAYGUI { get; set; }
        public bool DAXEM { get; set; }
    }

    public class WebCafeDataContext(DbContextOptions<WebCafeDataContext> options) : DbContext(options)
    {
        public DbSet<USER> USERs { get; set; }
        public DbSet<CATEGORy> CATEGORies { get; set; }
        public DbSet<PRODUCT> PRODUCTs { get; set; }
        public DbSet<ORDER> ORDERs { get; set; }
        public DbSet<ORDER_DETAIL> ORDER_DETAILs { get; set; }
        public DbSet<BOOKING> BOOKINGs { get; set; }
        public DbSet<CONTACT> CONTACTs { get; set; }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<USER>().Property(x => x.NGAYSINH).HasColumnType("date");
            b.Entity<ORDER>().Property(x => x.NGAYLAP).HasColumnType("datetime");
            b.Entity<BOOKING>().Property(x => x.THOIGIAN).HasColumnType("datetime");
            b.Entity<BOOKING>().Property(x => x.NGAYTAO).HasColumnType("datetime");
            b.Entity<CONTACT>().Property(x => x.NGAYGUI).HasColumnType("datetime");
            // Bảng có trigger thì EF phải biết, nếu không câu lệnh OUTPUT sẽ lỗi
            b.Entity<ORDER_DETAIL>().ToTable("ORDER_DETAILS", t => t.HasTrigger("TRG_UpdateTotalAmount"));
        }
    }
}
