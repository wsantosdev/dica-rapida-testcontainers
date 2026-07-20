using Microsoft.AspNetCore.Mvc;
using WSantos.Dev.TodoList.Domain;
using WSantos.Dev.TodoList.Ports;

namespace WSantos.Dev.TodoList.Adapters.Http;

public static class CreateTodoEndpoint
{
    extension(WebApplication app)
    {
        public void MapCreateTodoEndpoint()
        {
            app.MapPost("/todo/create", async (
                    HttpContext http,
                    ITodoRepository repository,
                    CreateTodoCommand command) =>
                {
                    var todo = Todo.Create(command.Title);
                    await repository.Create(todo);

                    return Results.Created();
                })
                .WithName("CreateTodo")
                .Produces(StatusCodes.Status201Created);
        }
    }
}

public readonly record struct CreateTodoCommand(string Title);
