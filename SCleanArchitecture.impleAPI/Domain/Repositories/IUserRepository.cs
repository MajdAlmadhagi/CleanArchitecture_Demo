using SCleanArchitecture.SimpleAPI.Domain.Entities;

namespace SCleanArchitecture.SimpleAPI.Domain.Repositories;
//Repository is implemented in infrastructure layer 
public interface IUserRepository
{
    Task AddUserAsync(User user);
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task<User> GetUserByIdAsync(int id);//<User?>
    Task DeleteUserAsync(int id);
    Task UpdateUserAsync(User user);
}