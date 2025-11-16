using ToDoApp.Interfaces;

namespace ToDoApp
{
    public partial class App : Application
    {
        public App(ISettingsService settingsService)
        {
            InitializeComponent();
            settingsService.ApplyTheme(); // Apply theme before UI loads
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}