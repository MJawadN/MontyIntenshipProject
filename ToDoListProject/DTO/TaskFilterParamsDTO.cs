using ToDoListProject.Model;

namespace ToDoListProject.DTO
{
    public class TaskFilterParamsDTO
    {
        public DateTime? DueDate { get; set; }
        public bool? IsCompleted { get; set; }
        public Priority? Priority { get; set; }
        public Sort SortingType { get; set; } = Sort.Ascending;
    }

    public enum Sort
    {
        Ascending,
        Descending
    }
}