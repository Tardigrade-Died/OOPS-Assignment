using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ReportGenerator.Services;
using ReportGenerator.Models;

namespace ReportGenerator
{
    class Program
    {
        static async Task Main()
        {
            string filePath = "students.txt";
            Console.WriteLine("Loading Student Data....");

            List<Student> students = await StudentService.LoadStudentDataAsync(filePath);

            Console.WriteLine("Generating Reports...\n");

            var tasks = students.Select(async student =>
            {
                bool isSuccess = await ReportService.GenerateReportAsync(student);
                await NotificationService.SendNotificationAsync(student);
                return isSuccess;
                
            });

            bool[] results = await Task.WhenAll(tasks);

            Console.WriteLine("All reports completed.\n");
            Console.WriteLine("Report Summary:");
            Console.WriteLine($"Total Students: {students.Count}");
            Console.WriteLine($"Successful Reports: {results.Count(r => r)}");
            Console.WriteLine($"Failed Reports: {results.Count(r => !r)}");

        }

        public static async Task<List<Student>> LoadStudentDataAsync(string filePath)
        {
            var students = new List<Student>();

            string[] lines = await File.ReadAllLinesAsync(filePath);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 3 && int.TryParse(parts[0], out int id))
                {
                    students.Add(new Student
                    {
                        Id = id,
                        Name = parts[1].Trim(),
                        Department = parts[2].Trim()
                    });
                }
            }

            return students;
        }

        public static async Task<bool> GenerateReportAsync(Student student)
        {
            Console.WriteLine($"{student.Name} Report generation started.");
            await Task.Delay(1000);

            bool success = true;

            if (student.Name.Equals("Karan", StringComparison.OrdinalIgnoreCase))
            {
                success = false;
            }

            Console.WriteLine($"{student.Name} Report generated.");
            return success;
        }

        public static async Task SendNotificationAsync(Student student)
        {
            await Task.Delay(500);
            Console.WriteLine($"{student.Name} Notification Sent.");
        }
    }
}