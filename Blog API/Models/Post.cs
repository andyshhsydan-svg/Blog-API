namespace Blog_API.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public string UserId {  get; set; }
        public AppUser User { get; set; }
        public List<Comment> Comments { get; set;  }

        public List<Category> Categories {  get; set; }
    }
}
