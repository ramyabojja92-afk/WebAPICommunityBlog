using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPICommunityBlog.Data.Entities
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;


       
        [Required]
        public int UserId { get; set; }

        [ForeignKey("Post")]
        public int PostId { get; set; }

        public User User { get; set; } = null!;
        public Post Post { get; set; } = null!;
    }
}

