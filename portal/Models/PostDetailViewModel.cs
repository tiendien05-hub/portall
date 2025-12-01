using System.Collections.Generic;

namespace portal.Models
{
    public class PostDetailViewModel
    {
        public Post Post { get; set; }
        public IEnumerable<Comment> Comments { get; set; }
    }
}
