using WSantos.Dev.TodoList.Ports;

namespace WSantos.Dev.TodoList.Adapters.Http;

public static class FinishTodoEndpoint
{
    extension(WebApplication app)
    {
        public void MapFinishTodoEndpoint()
        {
            app.MapPost("/todo/finish", async (
                    HttpContext http,
                    ITodoRepository repository,
                    FinishTodoCommand command) =>
                {
                    await repository.Finish(command.TodoId);

                    return Results.NoContent();
                })
                .WithName("FinishTodo")
                .Produces(StatusCodes.Status204NoContent);
        }
    }
}

public readonly record struct FinishTodoCommand(Guid TodoId);