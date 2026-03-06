using System.ComponentModel.DataAnnotations;

namespace WebAPICommunityBlog.Data.Entities
{
    public class Post
    {
        public int Id { get; set; }

        
        public string Title { get; set; } 

        
        public string Text { get; set; } 

        // Foreign keys
        public int UserId { get; set; }
        public int CategoryId { get; set; }

        // Navigation properties
        public User? User { get; set; } 
        public Category? Category { get; set; } 
        public List<Comment> Comments { get; set; } = new ();
    }
}

