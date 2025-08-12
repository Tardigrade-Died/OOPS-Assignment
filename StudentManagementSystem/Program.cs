using System;

public class Program
{
    public static void Main()
    {
        StudentManager studentmanager = new StudentManager();
        studentmanager.StudentLimitReached += OnStudentLimitReached;

        int choice = 0;
        while (true)
        {
            Console.WriteLine("1. Add Student.");
            Console.WriteLine("2. Update Student.");
            Console.WriteLine("3. List all Student.");
            Console.WriteLine("4. Delete Student.");
            Console.WriteLine("5. View Top Scorer.");
            Console.WriteLine("6. Total count of students by department wise.");
            Console.WriteLine("7. Get Summary.");
            Console.WriteLine("8. Exit");
            Console.Write("Enter the Choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    try
                    {
                        Console.Write("Enter the ID: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter the Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter the Age: ");
                        int age = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter the Department: ");
                        string department = Console.ReadLine();

                        Console.Write("Enter the Marks: ");
                        int marks = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter the Level(Excellent/ Average/ Improving):");
                        string levelInput = Console.ReadLine();

                        Level level;
                        bool isValidLevel = Enum.TryParse(levelInput, true, out level);
                        if (!isValidLevel)
                        {
                            Console.WriteLine("Invalid level. Please enter Excellent, Average, or Improving.");
                            break;  // use break to return to menu, not exit program
                        }

                        Console.Write("Enter the Street: ");
                        string street = Console.ReadLine();

                        Console.Write("Enter the City: ");
                        string city = Console.ReadLine();

                        Console.Write("Enter the Pincode: ");
                        string pincode = Console.ReadLine();

                        Console.Write("Enter the State: ");
                        string state = Console.ReadLine();

                        Address studentaddress = new Address
                        {
                            Street = street,
                            City = city,
                            Pincode = pincode,
                            State = state
                        };

                        Student student = new Student(id, name, age, department, marks, studentaddress);
                        student.StudentLevel = level;
                        studentmanager.AddStudent(student);
                    }
                    catch (InvalidStudentException ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid input format. Please enter correct data types.");
                    }
                    break;


                case 2:
                    Console.Write("Enter the ID to Update: ");
                    int oldId = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter the Name: ");
                    string updateName = Console.ReadLine();

                    Console.Write("Enter the Age: ");
                    int updateAge = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter the Department: ");
                    string updateDepartment = Console.ReadLine();

                    Console.Write("Enter the Marks: ");
                    int updateMarks = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter the Street: ");
                    string updateStreet = Console.ReadLine();

                    Console.Write("Enter the City: ");
                    string updateCity = Console.ReadLine();

                    Console.Write("Enter the Pincode: ");
                    string updatePincode = Console.ReadLine();

                    Console.Write("Enter the State: ");
                    string updateState = Console.ReadLine();

                    Address updateAddress = new Address
                    {
                        Street = updateStreet,
                        City = updateCity,
                        Pincode = updatePincode,
                        State = updateState
                    };

                    studentmanager.UpdateStudent(oldId, updateName, updateDepartment, updateAge, updateMarks, updateAddress);
                    break;

                case 3:
                    studentmanager.ListAllStudents();
                    break;

                case 4:
                    Console.Write("Enter the ID of the student to delete: ");
                    int delId = int.Parse(Console.ReadLine());
                    studentmanager.DeleteStudent(delId);
                    break;

                case 5:
                    studentmanager.ShowTopScorer();
                    break;

                case 6:
                    studentmanager.GroupByDepartment();
                    break;

                case 7:
                    var summary = studentmanager.GetSummary();
                    Console.WriteLine($"Total Students: {summary.Item1} Average Mark: {summary.Item2}");
                    break;

                case 8:
                    Console.WriteLine("Exited");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please enter a number between 1 and 8.");
                    break;
            }
        }

        void OnStudentLimitReached()
        {
            Console.WriteLine("Students Limit Reached.");
        }
    }
}
