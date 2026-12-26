namespace DOAN_CLOUND.Models
{
    public record OrderLine(string Name, string Image, int Quantity, decimal Price);
    public record OrderHistory(int Id, DateTime? Date, decimal Total, List<OrderLine> Lines);
    public record HistoryPage(List<OrderHistory> Orders, List<BOOKING> Bookings);

    /// <summary>Giờ Việt Nam, không phụ thuộc múi giờ của máy chủ.</summary>
    public static class VnTime
    {
        private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);
    }
}
