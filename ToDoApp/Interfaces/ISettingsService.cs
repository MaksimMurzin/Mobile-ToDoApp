namespace ToDoApp.Interfaces
{
    public interface ISettingsService
    {
        bool IsDarkMode { get; set; }
        void ApplyTheme();
    }
}
