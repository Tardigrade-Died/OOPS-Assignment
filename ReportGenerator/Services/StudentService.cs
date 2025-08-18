using ReportGenerator.Models;

namespace ReportGenerator.Services
{
    public static class StudentService
    {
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

            // Some changes are there
        }
    }
}
