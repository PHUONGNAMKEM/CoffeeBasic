namespace DOAN_CLOUND.Models
{
    public record PostText(string Title, string Summary, string[] Body);

    /// <summary>Bài viết của trang blog, có sẵn hai ngôn ngữ.</summary>
    public record BlogPost(int Id, string Image, DateTime Date, PostText Vi, PostText En)
    {
        public PostText In(Lang lang) => lang.IsVi ? Vi : En;

        public static readonly BlogPost[] All =
        {
            new(1, "/images/cafesuatuoi.jpg", new(2024, 11, 20),
                new("Pha cà phê phin ngon tại nhà",
                    "Chỉ cần phin, cà phê xay vừa và nước vừa sôi là bạn đã có một ly đậm đà.",
                    new[]
                    {
                        "Tráng phin và ly bằng nước nóng trước khi pha. Phin ấm giúp nước giữ nhiệt và cà phê ra đều hơn.",
                        "Cho khoảng 20 gram cà phê xay vừa vào phin, lắc nhẹ cho phẳng rồi đặt nắp gài lên. Rót một ít nước nóng, chờ khoảng 30 giây cho cà phê nở.",
                        "Rót tiếp nước cho đầy phin và để cà phê nhỏ giọt trong khoảng 4 đến 5 phút. Chảy quá nhanh thì xay mịn hơn, chảy quá chậm thì xay thô hơn một chút."
                    }),
                new("How to brew good phin coffee at home",
                    "A phin filter, medium ground coffee and hot water are all you need for a rich cup.",
                    new[]
                    {
                        "Rinse the phin and the cup with hot water first. A warm filter keeps the heat and helps the coffee drip evenly.",
                        "Add about 20 grams of medium ground coffee, shake it gently to make it flat and put the press on top. Pour in a little hot water and wait about 30 seconds for the coffee to bloom.",
                        "Fill the phin with water and let it drip for 4 to 5 minutes. If it drips too fast, use a finer grind. If it drips too slowly, use a coarser one."
                    })),
            new(2, "/images/capuchinodam.jpg", new(2024, 11, 27),
                new("Arabica và Robusta khác nhau thế nào?",
                    "Hai loại hạt phổ biến nhất có hương vị và độ đậm rất khác nhau.",
                    new[]
                    {
                        "Arabica có vị chua nhẹ, hương thơm phức tạp và ít đắng. Loại hạt này hợp với các món pha máy và pha thủ công.",
                        "Robusta đắng hơn, đậm hơn và có nhiều caffeine hơn. Đây là hạt quen thuộc trong ly cà phê sữa đá của người Việt.",
                        "Nhiều quán trộn hai loại với nhau để vừa có hương thơm của Arabica, vừa có độ đậm của Robusta. Bạn có thể thử vài tỉ lệ để tìm vị mình thích."
                    }),
                new("Arabica or Robusta: what is the difference?",
                    "The two most common coffee beans have very different flavours.",
                    new[]
                    {
                        "Arabica is slightly sour, has a complex aroma and is less bitter. It works well for espresso drinks and hand brewing.",
                        "Robusta is stronger, more bitter and has more caffeine. It is the usual bean in Vietnamese iced milk coffee.",
                        "Many coffee shops mix the two to get the aroma of Arabica and the strength of Robusta. Try a few ratios to find the taste you like."
                    })),
            new(3, "/images/cafekemchay.jpg", new(2024, 12, 4),
                new("Giữ hạt cà phê thơm lâu hơn",
                    "Không khí, ánh sáng, hơi ẩm và nhiệt độ cao làm cà phê nhanh mất mùi.",
                    new[]
                    {
                        "Đựng hạt trong hũ kín, đục màu và để ở nơi khô mát. Tránh đặt gần bếp hoặc cửa sổ có nắng.",
                        "Chỉ xay lượng vừa đủ cho mỗi lần pha. Cà phê đã xay mất mùi nhanh hơn nhiều so với hạt nguyên.",
                        "Nên mua từng túi nhỏ và dùng trong vài tuần sau ngày rang thay vì mua nhiều để dành."
                    }),
                new("Keep your coffee beans fresh for longer",
                    "Air, light, moisture and heat make coffee lose its aroma quickly.",
                    new[]
                    {
                        "Store the beans in a sealed, dark container in a cool and dry place. Keep them away from the stove and sunny windows.",
                        "Only grind what you need for each cup. Ground coffee loses its aroma much faster than whole beans.",
                        "Buy small bags and use them within a few weeks after roasting instead of keeping a large stock."
                    }))
        };
    }
}
