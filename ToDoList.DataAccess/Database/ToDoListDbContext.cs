using Microsoft.EntityFrameworkCore;
using ToDoList.DataAccess.Entities;

namespace ToDoList.DataAccess.Database
{
    public class ToDoListDbContext : DbContext
    {
        public ToDoListDbContext(DbContextOptions<ToDoListDbContext> oprions) 
            : base(oprions)
        {   
        }

        public DbSet<TaskEntity> Tasks { get; set; }
    }
}
