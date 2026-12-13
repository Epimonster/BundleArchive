
namespace BundleArchive;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.WriteLine("BundleArchive");
        Console.WriteLine();

        Console.WriteLine($"Working directory: {Directory.GetCurrentDirectory()}");
        Console.WriteLine($"Executable: {Environment.ProcessPath}");

        Console.WriteLine("\nArguments:");

        foreach (string arg in args)
            Console.WriteLine($"  {arg}");

        return 0;
    }
}
