using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApi.Models
{
  
     public class SampleDbContext : DbContext
     {
         public SampleDbContext(DbContextOptions<SampleDbContext> options)
          : base(options)
         {
         }
         public DbSet<TinyURL> TinyURL { get; set; }
     }
    
     public class TinyURL
     {

         [Key]
         public string? code { get; set; }

         public string? shortURL { get; set; }

         public string? originalURL { get; set; }

         public int totalClicks { get; set; }

         public bool isPrivate { get; set; }
     }
    
}
