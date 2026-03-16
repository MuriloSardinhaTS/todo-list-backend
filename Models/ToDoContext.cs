using Microsoft.EntityFrameworkCore;

namespace ToDoListAPI.Models
{
    public class ToDoContext : DbContext
    {
        public ToDoContext(DbContextOptions<ToDoContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}