using EfCore.BestPractices;
using EfCore.BestPractices.Entities;
using EfCore.BestPractices.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CoreDbContext>(o => {
    o.UseNpgsql(builder.Configuration.GetConnectionString("best-practices"))
        .UseAsyncSeeding(async (context, _, ct) => {
            if (await context.Set<Blog>().AnyAsync(ct)) return;
            var authors = Enumerable.Range(1, 4).Select(i => new Author
            {
                FirstName = "Jo",
                LastName = $"Jo{i}",
                Pseudonym = $"JoTa{i}Ro",
                BirthDate = new DateTime(1990 + i, i, 10 + i, 10, 10, 10, DateTimeKind.Utc),
                Biography = i > 2 ? "I am a very good author" : "I am a questionable author"
            }).ToList();

            context.Set<Author>().AddRange(authors);
            await context.SaveChangesAsync(ct);

            var testData = Enumerable.Range(1, 20).Select(i => new Blog
            {
                Content = $"Blog asfkjaslfajlgaslg a{i}",
                Title = $"Blog {i}",
                Url = $"https://blog.com/entry/{i}",
                AuthorId = authors.ElementAt(i % 4).Id
            });

            context.Set<Blog>().AddRange(testData);
            await context.SaveChangesAsync(ct);
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("api/blogs/no-projection/with-author", async (CoreDbContext db) => {
        var blogs = await db.Blogs
            .AsNoTracking()
            .Include(b => b.Author)
            .ToListAsync();

        return Results.Ok(blogs.Select(x => BlogWithAuthorDto.CreateInstance(x.Id, x.Url, x.Title, x.Content, x.Author.Id, x.Author.Pseudonym)));
    })
    .WithTags("Blogs").WithName("BlogsWithAuthor-NoProjection");

app.MapGet("api/blogs/projection/with-author", async (CoreDbContext db) => {
        var blogs = await db.Blogs
            .AsNoTracking()
            .Select(x => BlogWithAuthorDto.CreateInstance(x.Id, x.Url, x.Title, x.Content, x.Author.Id, x.Author.Pseudonym))
            .ToListAsync();

        return Results.Ok(blogs);
    })
    .WithTags("Blogs")
    .WithName("GetBlogsWithAuthor-Projection");

app.MapGet("api/blogs/no-projection", async (CoreDbContext db) => {
        var blogs = await db.Blogs
            .AsNoTracking()
            .ToListAsync();

        // Entities are loaded into memory, and then projected into DTOs
        return Results.Ok(blogs.Select(x => BlogDto.CreateInstance(x.Id, x.Url, x.Title, x.Content)));

    })
    .WithTags("Blogs")
    .WithName("GetBlogsWithoutProjection");

app.MapPatch("api/blogs/hide", async (CoreDbContext db) => {
        foreach (var blog in db.Blogs)
            blog.Hidden = true;

        await db.SaveChangesAsync();
        return Results.NoContent();
    })
    .WithTags("blogs")
    .WithName("HideAllBlogs");

app.MapPatch("api/blogs/show", async (CoreDbContext db) => {
        await db.Blogs.ExecuteUpdateAsync(s => s
            .SetProperty(blog => blog.Hidden, false)
        );

        await db.SaveChangesAsync();
        return Results.NoContent();
    })
    .WithTags("blogs")
    .WithName("ShowBlogs");

app.MapGet("api/blogs/projection", async (CoreDbContext db) => {
        var blogs = await db.Blogs
            .AsNoTracking()
            .Select(x => BlogDto.CreateInstance(x.Id, x.Url, x.Title, x.Content))
            .ToListAsync();

        return Results.Ok(blogs);
    })
    .WithTags("Blogs")
    .WithName("GetBlogsWithProjection");


app.MapGet("/weatherforecast", () => {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

await using var scope = app.Services.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
var strategy = db.Database.CreateExecutionStrategy();
await strategy.ExecuteAsync(async () => await db.Database.MigrateAsync());

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}