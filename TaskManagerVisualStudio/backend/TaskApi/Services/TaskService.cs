using TaskApi.Models;

namespace TaskApi.Services;

public class TaskService : ITaskService
{
    private readonly List<TaskItem> _tasks = new();
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> GetAll()
    {
        return _tasks;
    }

    public TaskItem Create(CreateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required");
        }

        var task = new TaskItem
        {
            Id = _nextId++,
            Title = request.Title.Trim(),
            IsCompleted = false
        };

        _tasks.Add(task);
        return task;
    }

    public bool Complete(int id)
    {
        var task = _tasks.FirstOrDefault(x => x.Id == id);

        if (task is null)
        {
            return false;
        }

        task.IsCompleted = true;
        return true;
    }

    public bool Delete(int id)
    {
        var task = _tasks.FirstOrDefault(x => x.Id == id);

        if (task is null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }
}
