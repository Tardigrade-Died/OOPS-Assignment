class InvalidStudentException : Exception
{
    public InvalidStudentException(string message) : base(message)
    {
        Console.WriteLine(message);
    }
}