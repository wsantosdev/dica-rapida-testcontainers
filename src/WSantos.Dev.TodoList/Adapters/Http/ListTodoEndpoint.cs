using Microsoft.AspNetCore.Mvc;
using WSantos.Dev.TodoList.Ports;

namespace WSantos.Dev.TodoList.Adapters.Http;

public static class ListTodoEndpoint
{
    extension(WebApplication app)
    {
        public void MapListTodoEndpoint()
        {
            app.MapGet("/todo/list", async ( 
                ITodoRepository repository) =>
                    Results.Ok(await repository.List())
            )
            .WithName("ListTodo")
            .Produces(StatusCodes.Status200OK);
        }
    }
}
