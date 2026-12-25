using CommunityToolkit.Mvvm.ComponentModel;

namespace TodoList_Core;

public partial class TodoTask : ObservableObject
{
    public int Id { get; set; }
    public string Title { get; set; } = "";

    [ObservableProperty]
    private bool isDone;

    public string Category { get; set; } = "Покупки";
    public string Color { get; set; } = "Green";
    public List<Subtask> Subtasks { get; set; } = new();
}

public class Subtask
{
    public int Id { get; set; }
    public int TodoTaskId { get; set; }
    public string Title { get; set; } = "";
}