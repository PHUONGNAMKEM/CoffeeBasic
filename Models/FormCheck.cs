using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace DOAN_CLOUND.Models
{
    /// <summary>Kiểm tra dữ liệu nhập ở các form quản lý.</summary>
    public static class FormCheck
    {
        public const double MaxPrice = 1_000_000_000;

        /// <summary>Lỗi có sẵn của ASP.NET (sai kiểu số, quá dài...) là tiếng Anh, đổi thành câu theo ngôn ngữ đang chọn.</summary>
        public static void Translate(this ModelStateDictionary state, Lang lang)
        {
            foreach (var entry in state.Values.Where(v => v.Errors.Count > 0))
            {
                entry.Errors.Clear();
                entry.Errors.Add(lang["Giá trị không hợp lệ hoặc quá dài."]);
            }
        }

        /// <summary>Bỏ trống thì hợp lệ. So sánh kiểu này để loại luôn NaN.</summary>
        public static bool IsPrice(double? value) => value is null || (value >= 0 && value <= MaxPrice);
    }
}
