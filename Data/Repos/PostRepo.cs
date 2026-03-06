using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Data.Repos
{
    public class PostRepo : IPostRepo
    {
        

    private readonly AppDbContext _context;

        public PostRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<Post> GetAll()
        {
            return _context.Posts.ToList();
        }

        public Post? GetById(int id)
        {
            return _context.Posts.Find(id);
        }

        public Post Add(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
            return post;
        }

        public void Update(Post post)
        {
            _context.Posts.Update(post);
            _context.SaveChanges();
        }
        public void Delete(Post post)
        {
            _context.Posts.Remove(post);
            _context.SaveChanges();
        }
    }
}
