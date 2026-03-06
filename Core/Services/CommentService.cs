using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Core.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepo _commentRepo;
        private readonly IPostRepo _postRepo;
        public CommentService(ICommentRepo commentRepo, IPostRepo postRepo)
        {
            _commentRepo = commentRepo;
            _postRepo = postRepo;
        }

        public List<Comment> GetAll()
        {
            return _commentRepo.GetAll();
        }

        public Comment? GetById(int id)
        {
            return _commentRepo.GetById(id);
        }

        public List<Comment> GetByPostId(int postId)
        {
            return _commentRepo.GetByPostId(postId);
        }

        public Comment? Create(CommentDto dto)
        {
            var post = _postRepo.GetById(dto.PostId);

            if (post == null)
                return null;

            if (post.UserId == dto.UserId)
                return null;

            var comment = new Comment
            {
                Content = dto.Content,
                PostId = dto.PostId,
                UserId = dto.UserId,
                CreatedAt = DateTime.Now
            };

            return _commentRepo.Add(comment);
        }

        public Comment? Update(int id, CommentDto dto)
        {
            var comment = _commentRepo.GetById(id);

            if (comment == null)
                return null;

            comment.Content = dto.Content;

            _commentRepo.Update(comment);

            return comment;
        }

        public bool Delete(int id)
        {
            var comment = _commentRepo.GetById(id);

            if (comment == null)
                return false;

            _commentRepo.Delete(comment);

            return true;
        }

        public Comment Create(CommentDto dto, int userId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Comment> GetByPost(int postId)
        {
            throw new NotImplementedException();
        }
    }
}