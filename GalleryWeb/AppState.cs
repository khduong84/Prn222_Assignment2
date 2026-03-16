using GalleryBusiness;

namespace GalleryWeb
{
    public class AppState
    {
        public Session? CurrentSession { get; set; }
        public bool IsLoggedIn => CurrentSession != null;
        public bool IsAdmin => CurrentSession?.Role == "Admin";
        public bool IsStudent => CurrentSession?.Role == "Student";

        public event Action? OnChange;

        public void SetSession(Session? session)
        {
            CurrentSession = session;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
