using System;

namespace Core.Entities;

public class Player : BaseEntity 
{   
    
   
    public required string Name { get; set; }

    public required string Country { get; set; }

    public DateTime DateOfBirth { get; set; }
    public required string Role { get; set; }
}
