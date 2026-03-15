using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Registrando o serviço de contexto no container de injeção de dependência
builder.Services.AddDbContext<AppDbContext>(opts =>
{
    opts.UseInMemoryDatabase("TasksDb");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/tasks", async (AppDbContext context) => await context.Tasks.ToListAsync());

app.MapGet("/tasks/{id}", async (int id, AppDbContext context) => await context.Tasks.FindAsync(id) is Task task ? Results.Ok(task) : Results.NotFound());

app.MapGet("/tasks/completed", async (AppDbContext context) => await context.Tasks.Where(t => t.IsCompleted).ToListAsync());

app.MapPost("/tasks", async (Task task, AppDbContext context) =>
{
    context.Tasks.Add(task);
    await context.SaveChangesAsync();
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapPut("/tasks/{id}", async (int id, Task inputTask, AppDbContext context) =>
{
    var task = await context.Tasks.FindAsync(id);

    if (task is null) return Results.NotFound();

    task.Name = inputTask.Name;
    task.IsCompleted = inputTask.IsCompleted;

    await context.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/tasks/{id}", async (int id, AppDbContext context) =>
{
    if (await context.Tasks.FindAsync(id) is Task task)
    {
        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
        return Results.Ok(task);
    }

    return Results.NotFound();
});

app.Run();

class Task
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool IsCompleted { get; set; }
}

class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Task> Tasks { get; set; }
}
