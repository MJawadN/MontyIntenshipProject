using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using ToDoListProject.Data;
using ToDoListProject.DTO;
using ToDoListProject.Model;

namespace ToDoListProject.Repositories
{
    public class ToDoListRepository : IToDoListRepository
    {
        private readonly ToDoListContext _context;

        public ToDoListRepository(ToDoListContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ToDoList>> GetAllAsync()
        {
            return await _context.ToDoLists
                .Where(t=>t.ParentTaskId == null)
                .ToListAsync();
        }

        public async Task<ToDoList?> GetByIdAsync(int id)
        {
            return await _context.ToDoLists
                .FirstOrDefaultAsync(t => t.Id == id && t.ParentTaskId == null);
        }

        public async Task AddAsync(ToDoList task)
        {
            await _context.ToDoLists.AddAsync(task);
        }

        public async void Update(ToDoList task)
        {
            _context.ToDoLists.Update(task);
        }

        public async void Delete(ToDoList task)
        {
            _context.ToDoLists.Remove(task);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<ToDoList>> GetFilteredTasksAsync(TaskFilterParamsDTO filters)
        {
            IQueryable<ToDoList> query = _context.ToDoLists.Where(t => t.ParentTaskId == null).AsQueryable();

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

            if(filters.SortingType == Sort.Descending)
                query = query.OrderByDescending(s=>s.Id);
            else
                query = query.OrderBy(s => s.Id);


            return await query.ToListAsync();
        }   


        public async Task<IEnumerable<ToDoList>> GetSortedByPriorityAsync(string order)
        {
            var query = _context.ToDoLists
                .Where(t => t.ParentTaskId == null)
                .AsQueryable();

            query = order.ToLower() == "des"
                ? query.OrderByDescending(t => t.Priority)
                : query.OrderBy(t => t.Priority);

            return await query.ToListAsync();
        }

        public async Task<List<ToDoList>> GetTaskPaginatedAsync(int pageNumber, int pageSize)
        {
            return await _context.ToDoLists
                .Where(t => t.ParentTaskId == null)
                .OrderBy(t => t.Id) // Ensure consistent ordering
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


    }
}
