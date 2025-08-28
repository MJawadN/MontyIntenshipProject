using AutoMapper;
using System.Net.WebSockets;
using System.Threading.Tasks;
using ToDoListProject.DTO;
using ToDoListProject.Exceptions;
using ToDoListProject.Model;
using ToDoListProject.Repositories;

namespace ToDoListProject.Services
{
    public class SubTaskService : ISubTaskService
    {
        private readonly ISubTaskRepository _subTaskRepository;
        private readonly IMapper _mapper;

        public SubTaskService(ISubTaskRepository subTaskRepository, IMapper mapper)
        {
            _subTaskRepository = subTaskRepository;
            _mapper = mapper;
        }

        public async Task<List<GetSubTaskDTO>> GetSubTasksAsync(int taskId)
        {
            var tasks = await _subTaskRepository.GetSubTasksAsync(taskId);
            return _mapper.Map<List<GetSubTaskDTO>>(tasks);
        }

        public async Task<GetSubTaskDTO?> GetSubTaskByIdAsync(int taskId, int subtaskId)
        {
            var task = await _subTaskRepository.GetSubTaskByIdAsync(taskId, subtaskId);
            return _mapper.Map<GetSubTaskDTO>(task);
        }

        public async Task<int> CreateSubTaskAsync(int taskId, AddSubTaskDTO subTask)
        {
            subTask.ParentTaskId = taskId;
            var addedSub = _mapper.Map<ToDoList>(subTask);
            await _subTaskRepository.AddSubTaskAsync(addedSub);
            await _subTaskRepository.SaveChangesAsync();
            return addedSub.Id;
        }

        public async Task UpdateSubTaskAsync(int taskId, int subtaskId, UpdateSubtaskDTO subTask)
        {
            var existing = await _subTaskRepository.GetSubTaskByIdAsync(taskId, subtaskId);
            if (existing == null)
                throw new NoIdException("SubTask not found.");

            existing.Title = subTask.Title;
            existing.Description = subTask.Description;
            existing.DueDate = subTask.DueDate;
            existing.IsCompleted = subTask.IsCompleted;
            existing.Priority = subTask.Priority;
            existing.ParentTaskId = subTask.ParentTaskId;

            await _subTaskRepository.UpdateSubTaskAsync(existing);
            await _subTaskRepository.SaveChangesAsync();
        }

        public async Task DeleteSubTaskAsync(int taskId, int subtaskId)
        {
            var subTask = await _subTaskRepository.GetSubTaskByIdAsync(taskId, subtaskId);
            if (subTask == null)
                throw new NoIdException("SubTask not found.");

            await _subTaskRepository.DeleteSubTaskAsync(subTask);
            await _subTaskRepository.SaveChangesAsync();
        }

        public async Task<List<GetSubTaskDTO>> GetFilteredSubTasksAsync(int taskId, TaskFilterParamsDTO filters)
        {
            var filteredTasks = await _subTaskRepository.GetFilteredSubTasksAsync(taskId, filters);
            return _mapper.Map<List<GetSubTaskDTO>>(filteredTasks);
        }

        public async Task<List<GetSubTaskDTO>> GetPaginatedSubTasksAsync(int taskId, int pageNumber, int pageSize)
        {
            var subTasks = await _subTaskRepository.GetSubTaskPaginatedAsync(taskId, pageNumber, pageSize);
            var dtoList = _mapper.Map<List<GetSubTaskDTO>>(subTasks);
            return dtoList;
        }
    }
}
    