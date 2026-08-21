namespace Blog_API.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public string UserId { get; set; }
        public AppUser User {  get; set; }
        public int PostId {  get; set; }
        public Post Post {  get; set; }
    }
}
