using ToDoListProject.Model;

namespace ToDoListProject.DTO
{
    public class UpdateParentTaskDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public Priority Priority { get; set; }
        public int? ParentTaskId { get; set; }
    }
}
