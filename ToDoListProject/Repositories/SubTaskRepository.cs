using Microsoft.EntityFrameworkCore;
using ToDoListProject.Data;
using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Repositories
{
    public class SubTaskRepository : ISubTaskRepository
    {
        private readonly ToDoListContext _context;

        public SubTaskRepository(ToDoListContext context)
        {
            _context = context;
        }

        public async Task<List<ToDoList>> GetSubTasksAsync(int taskId)
        {
            return await _context.ToDoLists
                .Where(t => t.ParentTaskId == taskId)
                .ToListAsync();
        }

        public async Task<ToDoList?> GetSubTaskByIdAsync(int taskId, int subtaskId)
        {
            return await _context.ToDoLists
                .FirstOrDefaultAsync(t => t.Id == subtaskId && t.ParentTaskId == taskId);
        }

        public async Task AddSubTaskAsync(ToDoList subTask)
        {
            await _context.ToDoLists.AddAsync(subTask);
        }

        public async Task UpdateSubTaskAsync(ToDoList subTask)
        {
             await Task.CompletedTask;
             _context.ToDoLists.Update(subTask);
        }

        public async Task DeleteSubTaskAsync(ToDoList subTask)
        {
            await Task.CompletedTask;
            _context.ToDoLists.Remove(subTask);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }


        public async Task<List<ToDoList>> GetFilteredSubTasksAsync(int taskId, TaskFilterParamsDTO filters)
        {
            IQueryable<ToDoList> query = _context.ToDoLists.Where(s=>s.ParentTaskId == taskId).AsQueryable();

            if (filters.DueDate.HasValue)
            {
                var date = filters.DueDate.Value.Date;
                query = query.Where(t => t.DueDate.Date == date);
            }

            if (filters.IsCompleted.HasValue)
            {
                query = query.Where(t => t.IsCompleted == filters.IsCompleted.Value);
            }

            if (filters.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == filters.Priority.Value);
            }

            if (filters.SortingType == Sort.Descending)
                query = query.OrderByDescending(s => s.Id);
            else
                query = query.OrderBy(s => s.Id);


            return await query.ToListAsync();
        }
        public async Task<List<ToDoList>> GetSubTaskPaginatedAsync(int taskId, int pageNumber, int pageSize)
        {
            return await _context.ToDoLists
                .Where(t => t.ParentTaskId == taskId)
                .OrderBy(t => t.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

    }
}
