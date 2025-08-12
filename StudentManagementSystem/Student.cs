public class Student
{
    private int id, age, marks;
    private string name = "", department = "";

    public Student(int id, string name, int age, string department, int marks, Address address)
    {
        this.Id = id;
        this.Name = name;
        this.Age = age;
        this.Department = department;
        this.Marks = marks;
        this.StudentAddress = address;
        
    }

    public int Id
    {
        get { return id; }
        set
        {
            if (value <= 0)
                throw new InvalidStudentException("ID must be greater than 0");
            id = value;
        }
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidStudentException("Name cannot be empty");
            name = value;
        }
    }

    public int Age
    {
        get { return age; }
        set
        {
            if (value <= 0)
                throw new InvalidStudentException("Age must be greater than 0");
            age = value;
        }
    }

    public string Department
    {
        get { return department; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidStudentException("Department cannot be empty");
            department = value;
        }
    }

    public int Marks
    {
        get { return marks; }
        set
        {
            if (value < 0 || value > 100)
                throw new InvalidStudentException("Marks must be between 0 and 100");
            marks = value;
        }
    }

    public Level StudentLevel { get; set; }

    public Address StudentAddress { get; set; }
}

public enum Level
{
    Excellent,
    Average,
    Improving
}

public struct Address
{
    public string Street;
    public string City;
    public string Pincode;
    public string State;
}
