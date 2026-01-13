using System;
using Microsoft.EntityFrameworkCore;
using TECHNOTES.Domain.Notes;

namespace TECHNOTES.Infrastructure;

public class ApplicationDbContext : DbContext
{
  public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
  { 
    
  }
  
  public DbSet<Note> Notes { get; set; }
}