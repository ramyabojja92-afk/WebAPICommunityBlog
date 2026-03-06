using Microsoft.Extensions.Hosting;
using System.ComponentModel.DataAnnotations;

namespace WebAPICommunityBlog.Data.Entities
{
    public class Category
    {
        public int Id { get; set; }

        
        public string Name { get; set; }

        public List<Post> Posts { get; set; } = new ();
    }
}
    
