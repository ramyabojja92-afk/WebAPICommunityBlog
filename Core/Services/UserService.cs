using WebAPICommunityBlog.Core.Interfaces;
using WebAPICommunityBlog.Data.DTOs;
using WebAPICommunityBlog.Data.Entities;
using WebAPICommunityBlog.Data.Interfaces;

namespace WebAPICommunityBlog.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;

        public UserService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public User? GetById(int id)
        {
            return _userRepo.GetById(id);
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            // If repo is sync, this does not need async
            return _userRepo.GetByUsernameAndPassword(dto.Username, dto.Password);
        }

        public User Register(RegisterDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password
            };

            return _userRepo.Add(user);
        }

        public User? Update(int id, RegisterDto dto)
        {
            var user = _userRepo.GetById(id);

            if (user == null)
                return null;

            user.Username = dto.Username;
            user.Email = dto.Email;
            user.Password = dto.Password;

            _userRepo.Update(user);

            return user;
        }

        public bool Delete(int id)
        {
            var user = _userRepo.GetById(id);

            if (user == null)
                return false;

            _userRepo.Delete(user);
            return true;
        }
    }
}