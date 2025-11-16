using System.Collections.ObjectModel;
using System.ComponentModel;
using ToDoApp.Models;

namespace ToDoApp.ViewModels
{
    public class TodoViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TodoItem> Items { get; set; } = new();
        public Command<TodoItem> ToggleCompleteCommand { get; }
        public Command AddItemCommand { get; }

        public TodoViewModel()
        {
            AddItemCommand = new Command(AddItem);
            ToggleCompleteCommand = new Command<TodoItem>(ToggleComplete);

        }

        void AddItem()
        {
            Items.Add(new TodoItem { Title = "New Task", IsCompleted = false });
        }

        void ToggleComplete(TodoItem item)
        {
            item.IsCompleted = !item.IsCompleted;
            OnPropertyChanged(nameof(Items));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
