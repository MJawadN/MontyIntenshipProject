using Microsoft.EntityFrameworkCore;
using ToDoListProject.Model;

namespace ToDoListProject.Data
{
    public class ToDoListContext(DbContextOptions<ToDoListContext> options) : DbContext(options)
    {
        public DbSet<ToDoList> ToDoLists { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ToDoList>()
                .Property(e => e.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<ToDoList>()
                .HasMany(t => t.SubTasks)
                .WithOne(t => t.ParentTask)
                .HasForeignKey(t => t.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
