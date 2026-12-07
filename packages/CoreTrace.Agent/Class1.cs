namespace CoreTrace;

public static class Trace
{
    public static void Record(string name)
    {
        Console.WriteLine(name);
    }
}


public class TraceEvent
{
    public string Name {get;set;}
    public DateTime Timestamp {get;set;}
}
