namespace MinimalAPIs.Data;
using Microsoft.EntityFrameworkCore;
using MinimalAPIs.Models;

public class TodoDbContext : DbContext
{
    public DbSet<TodoItem> TodoItems { get; set; }
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
        
    }   
}