using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace ToDoListApp.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // Log to console for testing
            Console.WriteLine($"Email to: {email}\nSubject: {subject}\nMessage: {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}