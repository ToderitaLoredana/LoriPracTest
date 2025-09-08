using FluentValidation;
using LoredanaTesting.Api.Application.Notes.Commands;
using LoredanaTesting.Api.Application.Notes.Models;
using LoredanaTesting.Api.Application.Notes.Queries;
using LoredanaTesting.Api.Infrastructure.Mongo;
using MediatR;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// Mongo
var conn = builder.Configuration["Mongo:ConnectionString"]
           ?? "mongodb://app:devpass@localhost:27017/?authSource=admin";
var db   = builder.Configuration["Mongo:Database"] ?? "appdb";
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(conn));
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(db).GetCollection<Note>("notes"));
builder.Services.AddScoped<INoteRepository, NoteRepository>();

// MediatR + Validation
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateNote).Assembly));
builder.Services.AddValidatorsFromAssemblyContaining<CreateNoteValidator>();

// CORS
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ??
              new[] { "http://localhost:5088", "http://localhost:8080" };
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

// Endpoints → dispatch to MediatR
app.MapGet("/api/notes", async (int page, int pageSize, string? search, IMediator m)
    => Results.Ok(await m.Send(new GetNotesPage(page, pageSize, search))));

app.MapPost("/api/notes", async (CreateNote cmd, IMediator m)
    => Results.Created($"/api/notes", await m.Send(cmd)));

app.MapPatch("/api/notes/{id}/title", async (string id, UpdateTitle cmd, IMediator m)
    => (await m.Send(cmd with { Id = id })) is NoteDto n ? Results.Ok(n) : Results.NotFound());

app.MapPatch("/api/notes/{id}/done", async (string id, ToggleDone cmd, IMediator m)
    => (await m.Send(cmd with { Id = id })) is NoteDto n ? Results.Ok(n) : Results.NotFound());

app.MapDelete("/api/notes/{id}", async (string id, IMediator m)
    => await m.Send(new DeleteNote(id)) ? Results.NoContent() : Results.NotFound());

app.Run();
