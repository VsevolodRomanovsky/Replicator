using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Replicator.Models;

public class ScaffoldingResult
{
    public Assembly? CompiledAssembly { get; set; }
    public DbContext? DbContextInstance { get; set; }
    
    public DbContextOptions? DbContextOptions { get; set; } 
}