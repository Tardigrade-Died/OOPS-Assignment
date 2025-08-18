class StudentManager
{
    public delegate void StudentLimitHandler();

    public event StudentLimitHandler StudentLimitReached;
    private List<Student> students = new List<Student>();

    public void AddStudent(Student student)
    {
        students.Add(student);
        if (students.Count >= 5)
        {
            StudentLimitReached?.Invoke();
        }
    }


    public void ListAllStudents()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No Records found.");
            return;
        }
        foreach (var student in students)
        {
            Console.WriteLine($"ID: {student.Id} Name: {student.Name} Age: {student.Age} Department: {student.Department} Marks: {student.Marks} Level: {student.StudentLevel}\nStreet: {student.StudentAddress.Street} City: {student.StudentAddress.City} Pincode: {student.StudentAddress.Pincode} State: {student.StudentAddress.State}");
        }
        return;
    }

    public void UpdateStudent(int id, string newName, string newDepartment, int newAge, int newMarks, Address updateAddress)
    {
        var student = students.FirstOrDefault(s => s.Id == id);
        if (student != null)
        {
            student.Name = newName;
            student.Department = newDepartment;
            student.Age = newAge;
            student.Marks = newMarks;
            student.StudentAddress = updateAddress;
            Console.WriteLine("Updated Successfully.");
        }
        else
        {
            Console.WriteLine("No record found.");
        }
    }


    public void ShowTopScorer()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students available.");
            return;
        }
        int maxMark = students.Max(m => m.Marks);
        var topScorers = students.Where(s => s.Marks == maxMark).ToList();

        Console.WriteLine("Top Scorer(s):");
        foreach (var s in topScorers)
        {
            Console.WriteLine($"Name: {s.Name}, Marks: {s.Marks}");
        }
    }


    public void GroupByDepartment()
    {
        var res = students.GroupBy(g => g.Department);
        var count = res.Count();
        foreach (var group in res)
        {
            Console.WriteLine($"Department: {group.Key} \nCount Of Students: {group.Count()}");
            foreach (var details in group)
            {
                Console.WriteLine($"Name: {details.Name} Department: {details.Department} Age: {details.Age}");
            }
        }
    }


    public (int, double) GetSummary()
    {
        int totalStudents = students.Count();
        double averageMarks = students.Average(m => m.Marks);

        var summary = (totalStudents, averageMarks);

        return summary;
    }


    public void DeleteStudent(int id)
    {
        int removedCount = students.RemoveAll(s => s.Id == id);
        if (removedCount > 0)
            Console.WriteLine("Deleted Successfully.");
        else
            Console.WriteLine("No Record Found.");
    }

}