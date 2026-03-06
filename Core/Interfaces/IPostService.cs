using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Core.Interfaces
{
    public interface IPostService
    {

        Post Create(PostCreateDto dto);
        List<Post> GetAll();
        Post? GetById(int id);
        Post? Update(int id, PostCreateDto dto);
        bool Delete(int id);
        IEnumerable<Post> SearchByTitle(string title);
    }
}
