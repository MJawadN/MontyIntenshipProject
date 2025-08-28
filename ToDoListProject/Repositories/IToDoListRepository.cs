using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Repositories
{
    public interface IToDoListRepository
    {
        Task<IEnumerable<ToDoList>> GetAllAsync();
        Task<ToDoList?> GetByIdAsync(int id);
        Task AddAsync(ToDoList task);
        void Update(ToDoList task);
        void Delete(ToDoList task);
        Task SaveChangesAsync();
        Task<List<ToDoList>> GetFilteredTasksAsync(TaskFilterParamsDTO filters);
        Task<IEnumerable<ToDoList>> GetSortedByPriorityAsync(string order);
        Task<List<ToDoList>> GetTaskPaginatedAsync(int pageNumber, int pageSize);



    }
}
