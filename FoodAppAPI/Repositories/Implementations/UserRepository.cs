using FoodAppAPI.ApplicationContext;
using FoodAppAPI.Entities;
using FoodAppAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FoodAppAPI.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        //contructor injection
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            //generating the add queries and hold the state of the data
            await _context.Users.AddAsync(user);

            //add the data to the database
            await _context.SaveChangesAsync();
            return user;
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            //genearte a query to returning all data in the database
            return _context.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            //fetch the user that meet the condition; throws an exception if there is more than one user with same id
            return await _context.Users.Where(u => u.Id == id).SingleOrDefaultAsync();
        }

        public async Task<User> GetUserUUIDAsync(string uuid)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UUID == uuid);
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }
    }
}
