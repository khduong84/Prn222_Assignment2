using GalleryBusiness;
using GalleryRepositories;

namespace GalleryDataAccess
{
    public class UserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ISessionRepository _sessionRepository;

        public UserService(IUserRepository userRepository, ISessionRepository sessionRepository)
        {
            _userRepository = userRepository;
            _sessionRepository = sessionRepository;
        }

        public async Task<Session?> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null || user.Password != password) // In a real app, use hashing!
            {
                return null;
            }

            var session = new Session
            {
                SessionId = Guid.NewGuid().ToString(),
                UserId = user.Id,
                Role = user.Role,
                ExpiresAt = DateTime.Now.AddHours(2)
            };

            await _sessionRepository.AddAsync(session);
            return session;
        }

        public async Task LogoutAsync(string sessionId)
        {
            await _sessionRepository.DeleteAsync(sessionId);
        }

        public async Task<Session?> GetSessionAsync(string sessionId)
        {
            var session = await _sessionRepository.GetByIdAsync(sessionId);
            if (session != null && session.ExpiresAt < DateTime.Now)
            {
                await _sessionRepository.DeleteAsync(sessionId);
                return null;
            }
            return session;
        }
    }
}
