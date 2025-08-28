using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Repositories
{
    public interface ISubTaskRepository
    {
        Task<List<ToDoList>> GetSubTasksAsync(int taskId);
        Task<ToDoList?> GetSubTaskByIdAsync(int taskId, int subtaskId);
        Task AddSubTaskAsync(ToDoList subTask);
        Task UpdateSubTaskAsync(ToDoList subTask);
        Task DeleteSubTaskAsync(ToDoList subTask);
        Task SaveChangesAsync();
        Task<List<ToDoList>> GetFilteredSubTasksAsync(int taskId, TaskFilterParamsDTO filters);
        Task<List<ToDoList>> GetSubTaskPaginatedAsync(int taskId, int pageNumber, int pageSize);

    }
}
