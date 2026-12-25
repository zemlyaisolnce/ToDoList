using Microsoft.VisualStudio.TestTools.UnitTesting;
using TodoList_Core;

namespace TodoList_Tests;

[TestClass]
public class DatabaseTests
{
    private DatabaseService CreateDb() => new DatabaseService(":memory:");

    [TestMethod]
    public void Add_And_Get_Task_Works()
    {
        var db = CreateDb();

        db.AddTask("Купить батон", "Покупки", "Green");
        var tasks = db.GetTasks();

        Assert.AreEqual(1, tasks.Count);
        Assert.AreEqual("Купить батон", tasks[0].Title);
        Assert.IsFalse(tasks[0].IsDone);
    }

    [TestMethod]
    public void SetDone_AddSubtask_Delete_Works()
    {
        var db = CreateDb();
        var task = db.AddTask("Выпить чай", "Дом", "Orange");

        db.SetDone(task.Id, true);
        Assert.IsTrue(db.GetTasks()[0].IsDone);

        db.AddSubtask(task.Id, "Купить заварку");
        Assert.AreEqual(1, db.GetTasks()[0].Subtasks.Count);

        db.DeleteTask(task.Id);
        Assert.AreEqual(0, db.GetTasks().Count);
    }
}