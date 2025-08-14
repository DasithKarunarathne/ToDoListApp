using Microsoft.AspNetCore.Identity;

namespace ToDoListApp.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string full_name { get; set; } = null!;

    }
}
