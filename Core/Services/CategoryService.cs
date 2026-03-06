using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Core.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;

        public CategoryService(ICategoryRepo categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public List<Category> GetAll()
        {
            return _categoryRepo.GetAll();
        }

        public Category? GetById(int id)
        {
            return _categoryRepo.GetById(id);
        }

        public Category Create(string name)
        {
            var category = new Category
            {
                Name = name
            };

            return _categoryRepo.Add(category);
        }

        public Category? Update(int id, string name)
        {
            var category = _categoryRepo.GetById(id);

            if (category == null)
                return null;

            category.Name = name;

            _categoryRepo.Update(category);

            return category;
        }

        public bool Delete(int id)
        {
            var category = _categoryRepo.GetById(id);

            if (category == null)
                return false;

            _categoryRepo.Delete(category);

            return true;
        }
    }
}