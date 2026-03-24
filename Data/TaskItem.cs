using System;
using System.ComponentModel.DataAnnotations;

namespace scheDue.Data;

public class TaskItem
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public DateTime? DueDate { get; set; }
    
    public string Status { get; set; } = "Pending";
    
    public string? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
}
