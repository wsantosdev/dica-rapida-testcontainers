using Microsoft.EntityFrameworkCore;
using WSantos.Dev.TodoList.Adapters.Database;
using WSantos.Dev.TodoList.Adapters.Http;
using WSantos.Dev.TodoList.Ports;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddDbContext<TodoDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("TodoConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "My API v1");
    });
}

app.UseHttpsRedirection();

app.MapListTodoEndpoint();
app.MapCreateTodoEndpoint();
app.MapFinishTodoEndpoint();

app.Run();