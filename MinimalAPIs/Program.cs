using System.ComponentModel;
using MinimalAPIs;
using MinimalAPIs.Data;
using MinimalAPIs.Models;
using MinimalAPIs.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using MinimalAPIs.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Contenedor de dependencias para que cualquier endpoint que declare TodoDbContext context como parámetro recibirá la base de datos automáticamente
builder.Services.AddDbContext<TodoDbContext>(options =>
    options.UseSqlite("Data Source=todo.db"));

var app = builder.Build();

/* Justo antes de  MappGet  y de Run  es  donde  se escribe lo que  queremos que  se ejecute
List<TodoItem> Tasks = new List<TodoItem> 
{
    new TodoItem(1, "Crear función de sumar los mayores de 20", "InProgress"),
    new TodoItem(2, "Hacer prueba de integracion",  "Complete")
};
*/

// Mis endpoints
app.MapToEndpoints();

app.Run();



