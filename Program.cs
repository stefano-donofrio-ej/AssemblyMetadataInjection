using System.Reflection;

namespace AssemblyMetadataInjection;

class Program
{
    static void Main(string[] args)
    {
        var buildId = typeof(Program).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .FirstOrDefault(attribute => attribute.Key == "BuildId")
        ?.Value;
        
        Console.WriteLine($"Build ID: {buildId}");
    }
}