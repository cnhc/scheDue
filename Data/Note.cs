using System;
using System.ComponentModel.DataAnnotations;

namespace scheDue.Data;

public class Note
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
}
