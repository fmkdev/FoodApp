using FoodAppAPI.Entities;

namespace FoodAppAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> CreateUserAsync(User user);

        Task<User> UpdateUserAsync(User user); 

        Task<User> GetUserUUIDAsync(string uuid);

        Task<User> GetUserByIdAsync(int id);

        Task<List<User>> GetAllUsersAsync();
    }
}
