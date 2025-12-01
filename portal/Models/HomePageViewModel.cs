using System.Collections.Generic;

namespace portal.Models
{
    public class HomePageViewModel
    {
        // Tin nổi bật (Featured)
        public IEnumerable<Post> FeaturedPosts { get; set; }

        // Tin mới nhất
        public IEnumerable<Post> LatestPosts { get; set; }

        // Các chuyên mục nổi bật
        public IEnumerable<Category> PopularCategories { get; set; }

        // Tổng số bài viết
        public int TotalPosts { get; set; }

        // Tổng số chuyên mục
        public int TotalCategories { get; set; }
    }
}
