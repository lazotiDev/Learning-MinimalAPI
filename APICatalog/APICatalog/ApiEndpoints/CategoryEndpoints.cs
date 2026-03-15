using APICatalog.Context;
using APICatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace APICatalog.ApiEndpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this WebApplication app)
    {
        app.MapPost("/categories", async (Category category, ApplicationDbContext db) =>
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();

            return Results.Created($"/categories/{category.Id}", category);
        }).WithTags("Category");

        app.MapGet("/categories", async (ApplicationDbContext db) => { return await db.Categories.ToListAsync(); }).RequireAuthorization().WithTags("Category");

        app.MapGet("/categories/{id:int}", async (int id, ApplicationDbContext db) =>
        {
            return await db.Categories.FindAsync(id)
                        is Category category
                        ? Results.Ok(category)
                        : Results.NotFound();
        }).WithTags("Category");

        app.MapPut("/categories/{id:int}", async (int id, Category category, ApplicationDbContext db) =>
        {
            if (category.Id != id) return Results.BadRequest();

            var categoryDb = await db.Categories.FindAsync(id);

            if (categoryDb is null) return Results.NotFound();

            categoryDb.Name = category.Name;
            categoryDb.Description = category.Description;

            await db.SaveChangesAsync();

            return Results.Ok(category);
        }).WithTags("Category");

        app.MapDelete("/categories/{id:int}", async (int id, ApplicationDbContext db) =>
        {
            var category = await db.Categories.FindAsync(id);

            if (category is null) return Results.NotFound();

            db.Categories.Remove(category);
            await db.SaveChangesAsync();

            return Results.NoContent();
        }).WithTags("Category");
    }
}
