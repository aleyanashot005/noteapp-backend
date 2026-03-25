using NoteApp.API.Models;

namespace NoteApp.API.Repositories.Interfaces;

public interface IUserProfileRepository
{
    Task UpsertAsync(Guid userId, string email);
    Task<List<UserProfile>> GetAllAsync();
    Task<UserProfile?> GetByEmailAsync(string email);
    Task<bool> IsAdminAsync(Guid userId);
}
