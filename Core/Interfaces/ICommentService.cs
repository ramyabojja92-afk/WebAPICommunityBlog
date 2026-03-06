using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.DTOs;

namespace WebAPICommunityBlog.Core.Interfaces
{
    public interface ICommentService
    {
        List<Comment> GetAll();
        Comment? GetById(int id);
        List<Comment> GetByPostId(int postId);
        Comment Create(CommentDto dto);
        Comment? Update(int id, CommentDto dto);
        bool Delete(int id);
    }
}
