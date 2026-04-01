using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastrucuture.Data;

public class StoreContext(DbContextOptions options) : DbContext (options)
{
   public DbSet<Player> Players { get; set; }

}
