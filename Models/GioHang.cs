namespace DOAN_CLOUND.Models
{
    /// <summary>Một dòng trong giỏ hàng, lưu trong session dạng JSON.</summary>
    public class GioHang
    {
        public int Id_san_pham { get; set; }
        public string Ten_san_pham { get; set; }
        public string Anhbia { get; set; }
        public float Dongia { get; set; }
        public int Soluong { get; set; }
        public float Thanhtien => Soluong * Dongia;

        public GioHang() { }

        public GioHang(PRODUCT sanpham)
        {
            Id_san_pham = sanpham.ID;
            Ten_san_pham = sanpham.TENHANG;
            Anhbia = sanpham.HINHANH;
            Dongia = (float)(sanpham.GIA ?? 0);
            Soluong = 1;
        }
    }
}
