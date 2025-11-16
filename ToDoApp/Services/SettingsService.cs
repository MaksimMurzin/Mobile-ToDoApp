using ToDoApp.Interfaces;

namespace ToDoApp.Services
{
    public class SettingsService : ISettingsService
    {
        const string DarkModeKey = "IsDarkMode";
        public bool IsDarkMode
        {
            get => Preferences.Get(DarkModeKey, false);
            set
            {
                Preferences.Set(DarkModeKey, value);
                ApplyTheme();
            }
        }

        public void ApplyTheme()
        {
            Application.Current.UserAppTheme = IsDarkMode ? AppTheme.Dark : AppTheme.Light;

        }
    }
}
