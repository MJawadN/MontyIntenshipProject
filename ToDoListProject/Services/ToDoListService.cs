using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ToDoListProject.DTO;
using ToDoListProject.Exceptions;
using ToDoListProject.Model;
using ToDoListProject.Repositories;

namespace ToDoListProject.Services
{
    public class ToDoListService : IToDoListService
    {
        private readonly IToDoListRepository _repository;
        private readonly IMapper _mapper;

        public ToDoListService(IToDoListRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<GetTaskDTO>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllAsync();
            var responce = _mapper.Map<List<GetTaskDTO>>(tasks);
            return responce;
        }

        public async Task<GetTaskDTO?> GetTaskByIdAsync(int id)
        {

            var task = await _repository.GetByIdAsync(id);
            if(task == null)
                throw new NoIdException($"Task id#{id} was not found");
            return _mapper.Map<GetTaskDTO>(task);
        }

        public async Task<int> AddTaskAsync(AddParentTaskDTO task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
                throw new ArgumentException("Task title cannot be empty.");

            var addedTask = _mapper.Map<ToDoList>(task);
            await _repository.AddAsync(addedTask);
            await _repository.SaveChangesAsync();

            return addedTask.Id;
        }

        public async Task UpdateTaskAsync(UpdateParentTaskDTO task)
        {
            var existingTask = await _repository.GetByIdAsync(task.Id);
            if (existingTask == null)
                throw new NoIdException("Task not found.");

            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.DueDate = task.DueDate;
            existingTask.Priority = task.Priority;
            existingTask.ParentTaskId = task.ParentTaskId;

            _repository.Update(existingTask);
            await _repository.SaveChangesAsync();

        }

        public async Task DeleteTaskAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                throw new NoIdException("Task not found.");

            _repository.Delete(task);
            await _repository.SaveChangesAsync();
        }

        public async Task<bool> MarkTaskAsCompleted(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                throw new NoIdException("Task not found.");

            // Check if all subtasks are completed
            if (task.SubTasks.Any(st => !st.IsCompleted))
                throw new InvalidOperationException("Cannot complete task while subtasks are incomplete.");

            task.IsCompleted = true;
            _repository.Update(task);
            await _repository.SaveChangesAsync();

            return true;
        }

        public async Task<List<GetTaskDTO>> GetFilteredTasksAsync(TaskFilterParamsDTO filters)
        {
            var filteredTasks = await _repository.GetFilteredTasksAsync(filters);
            return _mapper.Map<List<GetTaskDTO>>(filteredTasks);
        }

        public async Task<List<GetTaskDTO>> GetSortedTasksByPriorityAsync(string order)
        {
            var tasks = await _repository.GetSortedByPriorityAsync(order);
            return _mapper.Map<List<GetTaskDTO>>(tasks);
        }
        
        public async Task<List<GetTaskDTO>> GetPaginatedTasksAsync(int pageNumber, int pageSize)
        {
            var tasks = await _repository.GetTaskPaginatedAsync(pageNumber, pageSize);

            var dtoList = _mapper.Map<List<GetTaskDTO>>(tasks);
            return dtoList;
        }

    }
}
