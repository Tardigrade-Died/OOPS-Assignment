using ReportGenerator.Models;

namespace ReportGenerator.Services
{
    public static class NotificationService
    {
        public static async Task SendNotificationAsync(Student student)
        {
            await Task.Delay(500);
            Console.WriteLine($"{student.Name} Notification Sent.");
        }
    }
}
