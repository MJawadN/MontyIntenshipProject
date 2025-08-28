using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Services
{
    public interface ISubTaskService
    {
        Task<List<GetSubTaskDTO>> GetSubTasksAsync(int taskId);
        Task<GetSubTaskDTO?> GetSubTaskByIdAsync(int taskId, int subtaskId);
        Task<int> CreateSubTaskAsync(int taskId, AddSubTaskDTO subTask);
        Task UpdateSubTaskAsync(int taskId, int subtaskId, UpdateSubtaskDTO subTask);
        Task DeleteSubTaskAsync(int taskId, int subtaskId);
        Task<List<GetSubTaskDTO>> GetFilteredSubTasksAsync(int taskId, TaskFilterParamsDTO filters);
        Task<List<GetSubTaskDTO>> GetPaginatedSubTasksAsync(int taskId, int pageNumber, int pageSize);
    }
}
