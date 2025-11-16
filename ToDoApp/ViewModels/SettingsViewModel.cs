using ToDoApp.Interfaces;

namespace ToDoApp.ViewModels
{
    public class SettingsViewModel : BaseViewModel
    {
        private readonly ISettingsService _settings;

        public SettingsViewModel(ISettingsService settings)
        {
            _settings = settings;
            IsDarkMode = _settings.IsDarkMode;
        }

        private bool _isDarkMode;
        public bool IsDarkMode
        {
            get => _isDarkMode;
            set
            {
                if (SetProperty(ref _isDarkMode, value))
                    _settings.IsDarkMode = value;
            }
        }

    }
}
