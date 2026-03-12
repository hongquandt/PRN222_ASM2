using GalleryBusiness;

namespace SP26_PRN222
{
    public class UserSession
    {
        public User? User { get; set; }
        public bool IsLoggedIn => User != null;
        public string Role => User?.Role ?? string.Empty;
        
        public event Action? OnChange;

        public void Login(User user)
        {
            User = user;
            NotifyStateChanged();
        }

        public void Logout()
        {
            User = null;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
