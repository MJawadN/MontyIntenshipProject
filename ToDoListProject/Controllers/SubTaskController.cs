using Microsoft.AspNetCore.Mvc;
using ToDoListProject.DTO;
using ToDoListProject.Model;
using ToDoListProject.Services;

namespace ToDoListProject.Controllers
{
    [Route("api/tasks/{taskId}/subtasks")]
    [ApiController]
    public class SubTaskController : ControllerBase
    {
        private readonly ISubTaskService _subTaskService;

        public SubTaskController(ISubTaskService subTaskService)
        {
            _subTaskService = subTaskService;
        }

        [HttpGet]
        public async Task<ActionResult<List<GetSubTaskDTO>>> GetSubTasks(int taskId)
        {
            return Ok(await _subTaskService.GetSubTasksAsync(taskId));
        }

        [HttpGet("{subtaskId}")]
        public async Task<ActionResult<GetSubTaskDTO>> GetSubTask(int taskId, int subtaskId)
        {
            var subtask = await _subTaskService.GetSubTaskByIdAsync(taskId, subtaskId);
            if (subtask == null) return NotFound();
            return Ok(subtask);
        }

        [HttpPost]
        public async Task<ActionResult> CreateSubTask(int taskId, [FromBody] AddSubTaskDTO subTask)
        {
            var created = await _subTaskService.CreateSubTaskAsync(taskId, subTask);
            return CreatedAtAction(nameof(GetSubTask), new { taskId, subtaskId = created }, null);
        }

        [HttpPut("{subtaskId}")]
        public async Task<ActionResult> UpdateSubTask(int taskId, int subtaskId, [FromBody] UpdateSubtaskDTO subTask)
        {
            if (subtaskId != subTask.Id)
                return BadRequest("ID mismatch");

            await _subTaskService.UpdateSubTaskAsync(taskId, subtaskId, subTask);

            return NoContent();
        }

        [HttpDelete("{subtaskId}")]
        public async Task<ActionResult> DeleteSubTask(int taskId, int subtaskId)
        {
            await _subTaskService.DeleteSubTaskAsync(taskId, subtaskId);

            return NoContent();
        }

        ////Filter By ...
        [HttpGet("filter")]
        public async Task<ActionResult<List<GetTaskDTO>>> FilterSubTasks(int taskId, [FromQuery] TaskFilterParamsDTO filters)
        {
            var filteredTasks = await _subTaskService.GetFilteredSubTasksAsync(taskId, filters);
            return Ok(filteredTasks);
        }


        //Pagination
        [HttpGet("{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<List<GetTaskDTO>>> GetPaginatedTasks(int taskId, int pageNumber, int pageSize)
        {
            var result = await _subTaskService.GetPaginatedSubTasksAsync(taskId, pageNumber, pageSize);
            return Ok(result);
        }
    }
}
