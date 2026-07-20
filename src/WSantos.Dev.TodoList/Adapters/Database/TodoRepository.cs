using System.Collections.Immutable;
using WSantos.Dev.TodoList.Domain;
using WSantos.Dev.TodoList.Ports;

namespace WSantos.Dev.TodoList.Adapters.Database;

public class TodoRepository(TodoDbContext context) : ITodoRepository
{
    public async Task<ImmutableArray<Todo>> List() => 
        [..context.Todos];

    public async Task Create(Todo todo)
    {
        await context.Todos.AddAsync(todo);
        await context.SaveChangesAsync();
    }

    public async Task Finish(Guid id)
    {
        var todo = context.Todos.FirstOrDefault(t => t.Id == id);
        if (todo is null)
            return;
        
        context.Todos.Remove(todo);
        await context.SaveChangesAsync();
    }
}