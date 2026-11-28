namespace UniversityEventsConsole;

public class InvalidEventException : Exception
{
    public InvalidEventException(string message) : base(message)
    {
    }
}
