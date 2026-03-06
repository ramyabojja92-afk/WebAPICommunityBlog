using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Data.Interfaces
{
    public interface IUserRepo
    {
        User? GetById(int id);
        User? GetByUsernameAndPassword(string username, string password);
        User Add(User user);
        void Update(User user);
        void Delete(User user);
    }
}
