using TaskApi.Models;

namespace TaskApi.Services;

public interface ITaskService
{
    IReadOnlyList<TaskItem> GetAll();
    TaskItem Create(CreateTaskRequest request);
    bool Complete(int id);
    bool Delete(int id);
}
