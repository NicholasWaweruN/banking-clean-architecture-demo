// Infrastructure/Notifications/EmailService.cs
using BankingApp.Application.Interfaces;
using BankingApp.Application.Shared;
using BankingApp.Domain.ValueObjects;


namespace BankingApp.Infrastructure.Notifications
{
    public class EmailService : INotification
    {
        public Task<ResponseService<object>> SendAsync(string message)
        {
            Console.WriteLine($"[Email] {message}");
            return Task.FromResult(ResponseService<object>.Success("Email sent"));
        }
    }
}