namespace DOAN_CLOUND.Models
{
    /// <summary>
    /// Gom các danh mục trong bảng CATEGORIES thành nhóm trên trang shop và thực đơn.
    /// Món thuộc danh mục chưa có trong nhóm nào thì nằm ở nhóm "Khác", để không món nào bị ẩn.
    /// </summary>
    public static class Menu
    {
        private static readonly (string Name, int[] Categories)
            Drinks = ("Drinks", new[] { 10, 2, 3, 4, 5, 6 }), Desserts = ("Desserts", new[] { 9 }), Coffee = ("Coffee", new[] { 11, 1 });

        /// <summary>Các tab của trang shop.</summary>
        public static readonly (string Name, int[] Categories)[] Tabs = { ("Main Dish", new[] { 7, 8 }), Drinks, Desserts, Coffee };

        /// <summary>Các mục của trang thực đơn.</summary>
        public static readonly (string Name, int[] Categories)[] Sections =
            { ("BBQ", new[] { 7 }), ("Main Dish", new[] { 8 }), Desserts, Drinks, Coffee };

        public static List<(string Name, List<PRODUCT> Items)> Group(IEnumerable<PRODUCT> products, (string Name, int[] Categories)[] groups)
        {
            var all = products.ToList();
            var result = groups.Select(g => (g.Name, Items: all.Where(p => g.Categories.Contains(p.CATE_ID ?? 0))
                .OrderBy(p => Array.IndexOf(g.Categories, p.CATE_ID ?? 0)).ToList())).ToList();
            result.Add(("Khác", all.Where(p => !groups.Any(g => g.Categories.Contains(p.CATE_ID ?? 0))).ToList()));
            return result.Where(g => g.Items.Count > 0).ToList();
        }
    }
}
