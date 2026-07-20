namespace WSantos.Dev.TodoList.Domain;

public sealed class Todo(string title)
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Title { get; init; } = title;
    
    public static Todo Create(string title) =>
        new(title);
}
