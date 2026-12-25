namespace DOAN_CLOUND.Models
{
    /// <summary>Lưu ảnh sản phẩm tải lên. Trên server, Uploads:Path nằm ngoài thư mục app để không mất khi deploy.</summary>
    public class ProductImages(IConfiguration config, IWebHostEnvironment env)
    {
        private string Folder => config["Uploads:Path"] is { Length: > 0 } path ? path : Path.Combine(env.WebRootPath, "uploads");

        public static bool IsAllowed(IFormFile file) =>
            Path.GetExtension(file.FileName).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp";

        /// <summary>Trả về địa chỉ ảnh, ví dụ /uploads/abc.jpg.</summary>
        public string Save(IFormFile file)
        {
            Directory.CreateDirectory(Folder);
            var name = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            using var stream = File.Create(Path.Combine(Folder, name));
            file.CopyTo(stream);
            return "/uploads/" + name;
        }

        /// <summary>Chỉ xoá ảnh do người dùng tải lên, không đụng ảnh có sẵn của giao diện.</summary>
        public void Delete(string url)
        {
            if (url?.StartsWith("/uploads/") == true) File.Delete(Path.Combine(Folder, Path.GetFileName(url)));
        }
    }
}
