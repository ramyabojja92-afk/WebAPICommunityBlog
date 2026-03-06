using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;

namespace WebAPICommunityBlog.Core.Interfaces
{
    public interface IUserService
    {
        User Register(RegisterDto dto);
        Task<User?> LoginAsync(LoginDto dto);
        User? GetById(int id);
        User? Update(int id, RegisterDto dto);
        bool Delete(int id);
    }
}
