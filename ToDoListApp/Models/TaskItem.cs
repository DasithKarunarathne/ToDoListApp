using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace ToDoListApp.Models
{
    public class TaskItem
    {

        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } 
        public string UserId { get; set; } = null!;

        public ApplicationUser User { get; set; }
    }
}
