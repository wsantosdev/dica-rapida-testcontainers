using Microsoft.EntityFrameworkCore;
using WSantos.Dev.TodoList.Domain;

namespace WSantos.Dev.TodoList.Adapters.Database;

public sealed class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Todo>().HasKey(t => t.Id);
        
        base.OnModelCreating(modelBuilder);
    }
}