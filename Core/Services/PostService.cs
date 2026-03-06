using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Core.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepo _postRepo;

        public PostService(IPostRepo postRepo)
        {
            _postRepo = postRepo;
        }

        public Post Create(PostCreateDto dto)
        {
            var post = new Post
            {
                Title = dto.Title,
                Text = dto.Text,
                UserId = dto.UserId,
                CategoryId = dto.CategoryId
            };

            return _postRepo.Add(post);
        }

        public List<Post> GetAll()
        {
            return _postRepo.GetAll();
        }

        public Post? GetById(int id)
        {
            return _postRepo.GetById(id);
        }

        public Post? Update(int id, PostCreateDto dto)
        {
            var post = _postRepo.GetById(id);

            if (post == null)
                return null;

            post.Title = dto.Title;
            post.Text = dto.Text;
            post.UserId = dto.UserId;
            post.CategoryId = dto.CategoryId;

            _postRepo.Update(post);

            return post;
        }

        public bool Delete(int id)
        {
            var post = _postRepo.GetById(id);

            if (post == null)
                return false;

            _postRepo.Delete(post);
            return true;
        }

        public IEnumerable<Post> SearchByTitle(string title)
        {
            var posts = _postRepo.GetAll();
            return posts.Where(p => p.Title.Contains(title, StringComparison.OrdinalIgnoreCase));
        }
    }
}