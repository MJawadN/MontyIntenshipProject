using System.ComponentModel.DataAnnotations;

namespace ToDoListProject.Model
{
    public class ToDoList
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }
        public required bool IsCompleted { get; set; }
        public Priority Priority { get; set; }
        // Parent Task ID (nullable for root items)
        public int? ParentTaskId { get; set; }

        // Navigation to the parent task
        public ToDoList? ParentTask { get; set; }

         //Collection of child subtasks
        public ICollection<ToDoList> SubTasks { get; set; } = new List<ToDoList>();
    }

    public enum Priority
    {
        Low,
        Medium,
        High
    }
}
