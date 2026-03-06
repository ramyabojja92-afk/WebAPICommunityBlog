namespace WebAPICommunityBlog.Data.DTOs
{
    public class PostCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int CategoryId { get; set; }
    }
}
