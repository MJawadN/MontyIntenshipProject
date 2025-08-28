using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListProject.Data;
using ToDoListProject.DTO;
using ToDoListProject.Model;
using ToDoListProject.Repositories;
using ToDoListProject.Services;

namespace ToDoListProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoListController : ControllerBase
    {
        private readonly IToDoListService _toDoListService;

        public ToDoListController(IToDoListService toDoListService)
        {
            _toDoListService = toDoListService;
        }


        //Task CRUD
        [HttpGet]
        public async Task<ActionResult<List<GetTaskDTO>>> GetTasks()
        {
            return Ok(await _toDoListService.GetAllTasksAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetTaskDTO>> GetTaskById(int id)
        {
            var task = await _toDoListService.GetTaskByIdAsync(id);
            if(task == null)
                return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<ActionResult<AddParentTaskDTO>> AddTask(AddParentTaskDTO newTask)
        {
            if(newTask == null)
                return BadRequest();

            var newId = await _toDoListService.AddTaskAsync(newTask);
            return CreatedAtAction(nameof(GetTaskById), new { id = newId }, null);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTask(int id, [FromBody] UpdateParentTaskDTO updatedTask)
        {
            if (id != updatedTask.Id)
                return BadRequest(new { message = "Task ID mismatch." });

            await _toDoListService.UpdateTaskAsync(updatedTask);
            return NoContent();
            
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ToDoList>> DeleteTask(int id)
        {
            await _toDoListService.DeleteTaskAsync(id);
            return NoContent();            
        }

        //Mark As Completed
        [HttpPut("{id}/complete")]
        public async Task<ActionResult> MarkTaskAsCompleted(int id)
        {
            var success = await _toDoListService.MarkTaskAsCompleted(id);
            return Ok(new { success });

        }


        ////Filter By ...
        [HttpGet("filter")]
        public async Task<ActionResult<List<GetTaskDTO>>> FilterTasks([FromQuery] TaskFilterParamsDTO filters)
        {
            var filteredTasks = await _toDoListService.GetFilteredTasksAsync(filters);
            return Ok(filteredTasks);
        }


        ////Sort By Priority
        [HttpGet("sort")]
        public async Task<ActionResult<List<ToDoList>>> SortByPriority([FromQuery] string order = "des")
        {
            var tasks = await _toDoListService.GetSortedTasksByPriorityAsync(order);
            return Ok(tasks);
        }

        //Pagination
        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<List<GetTaskDTO>>> GetPaginatedTasks(int pageNumber, int pageSize)
        {
            var result = await _toDoListService.GetPaginatedTasksAsync(pageNumber, pageSize);
            return Ok(result);
        }


    }
}
