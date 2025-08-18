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

        
    }
}