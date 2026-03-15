using APICatalog.Context;
using APICatalog.Models;
using Microsoft.EntityFrameworkCore;

namespace APICatalog.ApiEndpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        app.MapPost("/products", async (Product product, ApplicationDbContext db) =>
        {
            db.Products.Add(product);
            await db.SaveChangesAsync();

            return Results.Created($"/products/{product.Id}", product);
        }).WithTags("Product");

        app.MapGet("/products", async (ApplicationDbContext db) => { return await db.Products.ToListAsync(); }).RequireAuthorization().WithTags("Product");

        app.MapGet("/products/{id:int}", async (int id, ApplicationDbContext db) =>
        {
            return await db.Products.FindAsync(id)
                        is Product product
                        ? Results.Ok(product)
                        : Results.NotFound();
        }).WithTags("Product");

        app.MapGet("/products/category/{idCategory:int}", async (int idCategory, ApplicationDbContext db) => { return await db.Products.Where(p => p.CategoryId == idCategory).ToListAsync(); }).WithTags("Product");

        app.MapPut("/products/{id:int}", async (int id, Product product, ApplicationDbContext db) =>
        {
            if (product.Id != id) return Results.BadRequest();

            var productDb = await db.Products.FindAsync(id);

            if (productDb is null) return Results.NotFound();

            productDb.Name = product.Name;
            productDb.Description = product.Description;
            productDb.Price = product.Price;
            productDb.Image = product.Image;
            productDb.BuyDate = product.BuyDate;
            productDb.Stock = product.Stock;
            productDb.CategoryId = product.CategoryId;

            await db.SaveChangesAsync();

            return Results.Ok(product);
        }).WithTags("Product");

        app.MapDelete("/products/{id:int}", async (int id, ApplicationDbContext db) =>
        {
            var product = await db.Products.FindAsync(id);

            if (product is null) return Results.NotFound();

            db.Products.Remove(product);
            await db.SaveChangesAsync();

            return Results.NoContent();
        }).WithTags("Product");
    }
}
