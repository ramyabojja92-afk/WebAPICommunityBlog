using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Data.Interfaces
{
    public interface ICommentRepo
    {
        List<Comment> GetAll();
        Comment? GetById(int id);
        List<Comment> GetByPostId(int postId);
        Comment Add(Comment comment);
        void Update(Comment comment);
        void Delete(Comment comment);
    }
}
