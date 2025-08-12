using ReportGenerator.Models;

namespace ReportGenerator.Services
{
    public static class ReportService
    {
        public static async Task<bool> GenerateReportAsync(Student student)
        {
            Console.WriteLine($"{student.Name} Report generation started.");
            await Task.Delay(1000);

            bool success = !student.Name.Equals("Karan", StringComparison.OrdinalIgnoreCase);
            Console.WriteLine($"{student.Name} Report generated.");
            return success;
        }
    }
}
