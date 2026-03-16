using GalleryBusiness;
using Microsoft.EntityFrameworkCore;

namespace GalleryRepositories
{
    public class SessionRepository : ISessionRepository
    {
        private readonly LibraryDbContext _context;

        public SessionRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Session?> GetByIdAsync(string sessionId)
        {
            return await _context.Sessions.Include(s => s.User).FirstOrDefaultAsync(s => s.SessionId == sessionId);
        }

        public async Task AddAsync(Session session)
        {
            await _context.Sessions.AddAsync(session);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string sessionId)
        {
            var session = await _context.Sessions.FindAsync(sessionId);
            if (session != null)
            {
                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteExpiredAsync()
        {
            var expired = _context.Sessions.Where(s => s.ExpiresAt < DateTime.Now);
            _context.Sessions.RemoveRange(expired);
            await _context.SaveChangesAsync();
        }
    }
}
