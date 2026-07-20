using System.Collections.Immutable;
using WSantos.Dev.TodoList.Domain;

namespace WSantos.Dev.TodoList.Ports;

public interface ITodoRepository
{
    Task<ImmutableArray<Todo>> List();
    
    Task Create(Todo todo);
    
    Task Finish(Guid id);
}