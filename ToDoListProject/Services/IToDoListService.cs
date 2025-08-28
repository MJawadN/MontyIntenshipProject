using ToDoListProject.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoListProject.DTO;

namespace ToDoListProject.Services
{
    public interface IToDoListService
    {
        Task<List<GetTaskDTO>> GetAllTasksAsync();
        Task<GetTaskDTO?> GetTaskByIdAsync(int id);
        Task <int>AddTaskAsync(AddParentTaskDTO task);
        Task UpdateTaskAsync(UpdateParentTaskDTO task);
        Task DeleteTaskAsync(int id);
        Task<bool> MarkTaskAsCompleted(int id);
        Task<List<GetTaskDTO>> GetFilteredTasksAsync(TaskFilterParamsDTO filters);
        Task<List<GetTaskDTO>> GetSortedTasksByPriorityAsync(string order);
        Task<List<GetTaskDTO>> GetPaginatedTasksAsync(int pageNumber, int pageSize);

    }
}
