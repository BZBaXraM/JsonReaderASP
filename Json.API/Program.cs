using System.Text.Json;
using Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/persons", async () =>
{
    await using FileStream fs = new("/Users/baxram/RiderProjects/Json/JsonConsoleApp/data.json", FileMode.OpenOrCreate);
    var person = await JsonSerializer.DeserializeAsync<Person[]>(fs);

    return Results.Ok(person ?? []);
});

app.MapGet("/persons/{id:int}", async (int id) =>
{
    await using FileStream fs = new("/Users/baxram/RiderProjects/Json/JsonConsoleApp/data.json", FileMode.OpenOrCreate);
    var persons = await JsonSerializer.DeserializeAsync<Person[]>(fs);

    var person = persons?.FirstOrDefault(x => x.Id == id);

    return person != null
        ? Results.Ok(person)
        : Results.NotFound($"Person is not found with {id}");
});

app.Run();