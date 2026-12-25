using Dapper;
using Microsoft.Data.Sqlite;

namespace TodoList_Core;

public class DatabaseService
{
    private readonly SqliteConnection _db;

    public DatabaseService(string dbPath)
    {
        _db = new SqliteConnection($"Data Source={dbPath}");
        _db.Open();

        _db.Execute(@"
            CREATE TABLE IF NOT EXISTS Tasks (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT,
                IsDone INTEGER,
                Category TEXT,
                Color TEXT
            );
            CREATE TABLE IF NOT EXISTS Subtasks (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                TodoTaskId INTEGER,
                Title TEXT
            );");
    }

    public List<TodoTask> GetTasks()
    {
        var tasks = _db.Query<TodoTask>("SELECT * FROM Tasks").ToList();
        var subs = _db.Query<Subtask>("SELECT * FROM Subtasks").ToList();

        foreach (var t in tasks)
            t.Subtasks = subs.Where(s => s.TodoTaskId == t.Id).ToList();

        return tasks;
    }

    public TodoTask AddTask(string title, string category, string color)
    {
        var task = new TodoTask { Title = title, Category = category, Color = color, IsDone = false };
        task.Id = _db.ExecuteScalar<int>(
            "INSERT INTO Tasks (Title, IsDone, Category, Color) VALUES (@Title, @IsDone, @Category, @Color); SELECT last_insert_rowid();",
            task);
        return task;
    }

    public void DeleteTask(int id)
    {
        _db.Execute("DELETE FROM Subtasks WHERE TodoTaskId = @id", new { id });
        _db.Execute("DELETE FROM Tasks WHERE Id = @id", new { id });
    }

    public void SetDone(int id, bool isDone)
    {
        _db.Execute("UPDATE Tasks SET IsDone = @isDone WHERE Id = @id", new { id, isDone });
    }

    public void AddSubtask(int taskId, string title)
    {
        _db.Execute("INSERT INTO Subtasks (TodoTaskId, Title) VALUES (@taskId, @title)", new { taskId, title });
    }
}