using ToDoListProject.Model;

namespace ToDoListProject.DTO
{
    public class AddParentTaskDTO
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public required bool IsCompleted { get; set; } = false;
        public Priority Priority { get; set; }
    }
}
