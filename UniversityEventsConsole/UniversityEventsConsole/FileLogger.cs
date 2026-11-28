namespace UniversityEventsConsole;

public class FileLogger
{
    private readonly string _filePath;

    public FileLogger(string filePath = "events-log.txt")
    {
        _filePath = filePath;
    }

    public void LogSuccess(string operation)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | Success";
        WriteToFile(line);
    }

    public void LogError(string operation, string errorMessage)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {operation} | Error: {errorMessage}";
        WriteToFile(line);
    }

    private void WriteToFile(string message)
    {
        try
        {
            File.AppendAllText(_filePath, message + Environment.NewLine);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Log faylına yazmaq mümkün olmadı: {ex.Message}");
        }
    }
}
