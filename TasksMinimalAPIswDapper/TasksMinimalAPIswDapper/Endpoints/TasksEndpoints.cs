using Dapper.Contrib.Extensions;
using TasksMinimalAPIswDapper.Data;
using static TasksMinimalAPIswDapper.Data.TaskContext;

namespace TasksMinimalAPIswDapper.Endpoints;

public static class TasksEndpoints
{
    public static void MapTasksEndpoints(this WebApplication app)
    {
        app.MapGet("/", () => $"Welcome to Tasks API {DateTime.Now}");

        app.MapGet("/tasks", async (GetConnection connectionGetter) =>
        {
            var con = await connectionGetter();

            var tasks = con.GetAll<TodoTask>().ToList();

            if (tasks is null)
                return Results.NotFound();

            return Results.Ok(tasks);
        });
        
        app.MapGet("/tasks/{id}", async (GetConnection connectionGetter, int id) =>
        {
            var con = await connectionGetter();

            //var task = con.Get<TodoTask>;

            //if (task is null)
            //    return Results.NotFound();

            //return Results.Ok(task);

            return con.Get<TodoTask>(id) is TodoTask task ? Results.Ok(task) : Results.NotFound();
        });

        app.MapPost("/tasks", async (GetConnection connectionGetter, TodoTask task) =>
        {
            var con = await connectionGetter();

            var id = con.Insert(task);

            return Results.Created($"/tasks/{id}", task);
        });

        app.MapPut("/tasks", async (GetConnection connectionGetter, TodoTask task) =>
        {
            var con = await connectionGetter();

            var id = con.Update(task);

            return Results.Ok();
        });

        app.MapDelete("/tasks/{id}", async (GetConnection connectionGetter, int id) =>
        {
            var con = await connectionGetter();

            var task = con.Get<TodoTask>(id);

            if (task is null)
                return Results.NotFound();

            con.Delete(task);

            return Results.Ok(task);
        });
    }
}
