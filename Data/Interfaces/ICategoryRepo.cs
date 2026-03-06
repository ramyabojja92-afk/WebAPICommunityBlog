using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Data.Interfaces
{
    public interface ICategoryRepo
    {
        List<Category> GetAll();
        Category? GetById(int id);
        Category Add(Category category);
        void Update(Category category);
        void Delete(Category category);
    }
}
