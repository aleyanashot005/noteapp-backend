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
        await _db.Database.ExecuteSqlRawAsync(
            @"INSERT INTO ""UserProfiles"" (""UserId"", ""Email"", ""IsAdmin"", ""CreatedAt"", ""LastSeenAt"")
              VALUES ({0}, {1}, false, {2}, {2})
              ON CONFLICT (""UserId"") DO UPDATE
              SET ""Email"" = EXCLUDED.""Email"", ""LastSeenAt"" = EXCLUDED.""LastSeenAt""",
            userId, email, DateTime.UtcNow);
    }

    public Task<List<UserProfile>> GetAllAsync()
        => _db.UserProfiles.OrderBy(u => u.Email).ToListAsync();

    public Task<UserProfile?> GetByEmailAsync(string email)
        => _db.UserProfiles.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> IsAdminAsync(Guid userId)
        => _db.UserProfiles.AnyAsync(u => u.UserId == userId && u.IsAdmin);
}
