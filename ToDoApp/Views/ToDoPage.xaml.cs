using System.Collections.ObjectModel;
using ToDoApp.Models; // Adjust namespace if needed

namespace ToDoApp.Views;

public partial class ToDoPage : ContentPage
{
    ObservableCollection<TodoItem> tasks = new();

    public ToDoPage()
    {
        InitializeComponent();
        todoListView.ItemsSource = tasks;
    }

    void OnAddTaskClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(taskEntry.Text))
        {
            tasks.Add(new TodoItem
            {
                Title = taskEntry.Text,
                IsCompleted = false
            });
            taskEntry.Text = string.Empty;
        }
    }

    private async void OnBackToHomeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///MainPage");
    }


    void OnDeleteSwipe(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.CommandParameter is TodoItem item)
        {
            tasks.Remove(item);
        }
    }
}