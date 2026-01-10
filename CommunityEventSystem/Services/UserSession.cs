using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public class UserSession
    {
        public Person? CurrentPerson { get; private set; }

        public bool IsLoggedIn => CurrentPerson != null;
        
        public bool IsAdmin => CurrentPerson is Admin;

        public event Action? OnChange;

        public bool IsSessionLoaded { get; private set; } = false;

        public void SetSessionLoaded()
        {
            IsSessionLoaded = true;
            NotifyStateChanged();
        }

        public void Login(Person person)
        {
            CurrentPerson = person;
            IsSessionLoaded = true; // Implicitly loaded if logged in
            NotifyStateChanged();
        }

        public void Logout()
        {
            CurrentPerson = null;
            // IsSessionLoaded remains true because we know we are logged out
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
