using Microsoft.EntityFrameworkCore;
using NoteApp.API.Data;
using NoteApp.API.Models;
using NoteApp.API.Repositories.Interfaces;

namespace NoteApp.API.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly AppDbContext _db;

    public UserProfileRepository(AppDbContext db) => _db = db;

    public async Task UpsertAsync(Guid userId, string email)
    {
        var profile = await _db.UserProfiles.FindAsync(userId);
        if (profile == null)
        {
            _db.UserProfiles.Add(new UserProfile
            {
                UserId = userId,
                Email = email
            });
        }
        else
        {
            profile.Email = email;
            profile.LastSeenAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
    }

    public Task<List<UserProfile>> GetAllAsync()
        => _db.UserProfiles.OrderBy(u => u.Email).ToListAsync();

    public Task<UserProfile?> GetByEmailAsync(string email)
        => _db.UserProfiles.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> IsAdminAsync(Guid userId)
        => _db.UserProfiles.AnyAsync(u => u.UserId == userId && u.IsAdmin);
}
