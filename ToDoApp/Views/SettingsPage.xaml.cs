namespace ToDoApp.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadDarkModeSetting();
    }

    void OnDarkModeToggled(object sender, ToggledEventArgs e)
    {
        bool isDarkMode = e.Value;
        Preferences.Set("IsDarkMode", isDarkMode); // this saves it to a persistent storage so this will be available on app restart
        ApplyTheme(isDarkMode);
    }

    private void ApplyTheme(bool isDarkMode)
    {
        Application.Current.UserAppTheme = isDarkMode ? AppTheme.Dark : AppTheme.Light;
    }

    private void LoadDarkModeSetting()
    {
        bool isDarkMode = Preferences.Get("IsDarkMode", false);
        ApplyTheme(isDarkMode);
        darkModeSwitch.IsToggled = isDarkMode;
    }
}