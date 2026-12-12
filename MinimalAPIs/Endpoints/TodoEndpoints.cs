namespace MinimalAPIs.Endpoints;
using MinimalAPIs.Data;
using Microsoft.EntityFrameworkCore;
using MinimalAPIs.DTOs;
using  MinimalAPIs.Models;

public static class TodoEndpoints
{

    public  static IEndpointRouteBuilder MapToEndpoints(this IEndpointRouteBuilder routes)
    {
        // Endpoint GET
        routes.MapGet("/", () => "Hello World!");

        // Obtenemos toda la lista de la bd
        routes.MapGet("/tasks", async(TodoDbContext context) => await context.TodoItems.ToListAsync());

        // Endpoit POST
        routes.MapPost("/tasks", async(CreateTodoDto dto, TodoDbContext context) =>
        {
            var nuevaTarea = new TodoItem(0, dto.Description, dto.State);
            await context.TodoItems.AddAsync(nuevaTarea);
            await context.SaveChangesAsync();

            return Results.Created($"/tasks/{nuevaTarea.Id}", nuevaTarea);

        });

        // Obtenemos el de el id que queremos
        routes.MapGet("/tasks/{id}", async(int id, TodoDbContext context) =>
        {
            var tareaEncontrada = await context.TodoItems.FirstOrDefaultAsync( t => t.Id == id);
            if (tareaEncontrada is not null)
            {
                return Results.Ok(tareaEncontrada);
            } else
            {
                return Results.NotFound();
            }
            
        });

        // Endpoint DELETE
        routes.MapDelete("/tasks/{id}", async(int id, TodoDbContext context)=>{
            var tareaEncontrada = await context.TodoItems.FirstOrDefaultAsync(t => t.Id == id);
            if(tareaEncontrada is null)
            {
                return Results.NotFound("No se ha encontrado la tarea");
            }
            else
            {
                context.TodoItems.Remove(tareaEncontrada);
                await context.SaveChangesAsync();
                return Results.NoContent();
            }
        });

        // Endpont UPDATE

        routes.MapPut("/tasks/{id}", async(int id, CreateTodoDto dto, TodoDbContext context)=>{
            var tareaEncontrada = await context.TodoItems.FirstOrDefaultAsync(t=> t.Id == id);
            if(tareaEncontrada is null)
            {
                return Results.NotFound("Tarea no encontrada");
            }
            else
            {
                tareaEncontrada.Description = dto.Description;
                tareaEncontrada.State = dto.State;
                await context.SaveChangesAsync();

                return Results.NoContent();
            }
        });

        return routes;
    }

}