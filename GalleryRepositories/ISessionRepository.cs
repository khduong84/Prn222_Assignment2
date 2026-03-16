using GalleryBusiness;

namespace GalleryRepositories
{
    public interface ISessionRepository
    {
        Task<Session?> GetByIdAsync(string sessionId);
        Task AddAsync(Session session);
        Task DeleteAsync(string sessionId);
        Task DeleteExpiredAsync();
    }
}
