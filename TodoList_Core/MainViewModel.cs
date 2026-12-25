using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace TodoList_Core;

public partial class MainViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    public ObservableCollection<TodoTask> Tasks { get; } = new();

    [ObservableProperty]
    private string newTitle = "";

    [ObservableProperty]
    private string newCategory = "Покупки";

    public MainViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public void Load()
    {
        Tasks.Clear();
        foreach (var t in _db.GetTasks())
            Tasks.Add(t);
    }

    [RelayCommand]
    private void Add()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
            return;

        string color = NewCategory == "Учёба" ? "Blue"
                     : NewCategory == "Дом" ? "Orange"
                     : "Green";

        var task = _db.AddTask(NewTitle.Trim(), NewCategory, color);
        Tasks.Add(task);
        NewTitle = "";
    }

    public void Toggle(TodoTask task, bool isDone)
    {
        task.IsDone = isDone;
        _db.SetDone(task.Id, isDone);
    }

    public void Delete(TodoTask task)
    {
        _db.DeleteTask(task.Id);
        Tasks.Remove(task);
    }

    public void AddSubtask(TodoTask task, string title)
    {
        _db.AddSubtask(task.Id, title);
        Load();
    }
}