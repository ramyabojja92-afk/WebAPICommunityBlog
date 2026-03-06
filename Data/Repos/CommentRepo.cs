using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Data.Repos
{
    public class CommentRepo : ICommentRepo
    {
        private readonly AppDbContext _context;

        public CommentRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<Comment> GetAll()
        {
            return _context.Comments.ToList();
        }

        public Comment? GetById(int id)
        {
            return _context.Comments
                           .FirstOrDefault(c => c.Id == id);
        }

        public List<Comment> GetByPostId(int postId)
        {
            return _context.Comments
                           .Where(c => c.PostId == postId)
                           .ToList();
        }

        public Comment Add(Comment comment)
        {
            _context.Comments.Add(comment);
            _context.SaveChanges();
            return comment;
        }

        public void Update(Comment comment)
        {
            _context.Comments.Update(comment);
            _context.SaveChanges();
        }

        public void Delete(Comment comment)
        {
            _context.Comments.Remove(comment);
            _context.SaveChanges();
        }
    }
}

