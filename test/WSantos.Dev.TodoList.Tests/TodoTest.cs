using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using WSantos.Dev.TodoList.Adapters.Database;
using WSantos.Dev.TodoList.Adapters.Http;
using WSantos.Dev.TodoList.Domain;
using WSantos.Dev.TodoList.Tests.Setup;

namespace WSantos.Dev.TodoList.Tests;

public class TodoTest(TodoWebApplicationFactory factory) 
    : IClassFixture<TodoWebApplicationFactory>, IDisposable, IAsyncDisposable
{
    [Fact]
    public async Task ShouldListTodo()
    {
        //Arrange
        const string todoTitle = "Todo 1";
        var todo = Todo.Create(todoTitle);
        var scope = factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
        await context.Todos.AddAsync(todo, CancellationToken.None);
        await context.SaveChangesAsync(CancellationToken.None);
        
        var client = factory.CreateClient();
        
        //Act
        var response = await client.GetAsync("/todo/list", CancellationToken.None);

        //Assert
        Assert.True(response.IsSuccessStatusCode);
        var responseString = await response.Content.ReadAsStringAsync(CancellationToken.None);
        var responseTodo = JsonSerializer.Deserialize<Todo[]>(responseString)!;
        Assert.Single(responseTodo);
    }
    
    [Fact]
    public async Task ShouldCreateTodo()
    {
        //Arrange
        const string todoTitle = "Todo 1";
        var client = factory.CreateClient();
        
        //Act
        var result = await client.PostAsJsonAsync("/todo/create",  
            new CreateTodoCommand(todoTitle), CancellationToken.None);

        //Assert
        Assert.True(result.IsSuccessStatusCode);
        var scope = factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
        var todo = context.Todos.FirstOrDefault(t => t.Title == todoTitle);
        Assert.NotNull(todo);
    }

    [Fact]
    public async Task ShouldFinishTodo()
    {
        //Arrange
        const string todoTitle = "Todo 1";
        var todo = Todo.Create(todoTitle);
        var scope = factory.Server.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TodoDbContext>();
        await context.Todos.AddAsync(todo, CancellationToken.None);
        await context.SaveChangesAsync(CancellationToken.None);
        
        var client = factory.CreateClient();
        
        //Act
        var result = await client.PostAsJsonAsync("/todo/finish",  
            new FinishTodoCommand(todo.Id), CancellationToken.None);

        //Assert
        Assert.True(result.IsSuccessStatusCode);
        Assert.Null(context.Todos.FirstOrDefault(t => todo.Id == t.Id));
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        factory.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        await factory.DisposeAsync();
    }
}