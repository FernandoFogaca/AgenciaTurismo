using System.IO;

public class LogService
{
    public void LogToConsole(string msg)
    {
        Console.WriteLine(msg);
    }

    public void LogToFile(string msg)
    {
        File.AppendAllText("log.txt", msg + "\n");
    }

    public void LogToMemory(string msg)
    {
        
    }
}