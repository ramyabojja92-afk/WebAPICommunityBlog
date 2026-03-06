using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Data.Interfaces
{
    public interface IPostRepo
    {

        List<Post> GetAll();
        Post? GetById(int id);
        Post Add(Post post);
        void Delete(Post post);
        void Update(Post post);
    }
}
