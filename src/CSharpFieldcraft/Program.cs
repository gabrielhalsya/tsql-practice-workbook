using CSharpFieldcraft.Demos;

namespace CSharpFieldcraft;

internal static class Program
{
    private static readonly (string Name, string Description, Func<Task> Run)[] Demos =
    [
        ("oop", "Object-oriented design and the vehicle factory", OopDemo.RunAsync),
        ("generics", "Generic contracts and an in-memory repository", GenericsDemo.RunAsync),
        ("delegates", "Delegates, built-in delegate types, and events", DelegatesDemo.RunAsync),
        ("linq", "Lambda expressions and LINQ", LinqDemo.RunAsync),
        ("async", "Tasks, cancellation, and safe shared state", AsyncDemo.RunAsync),
        ("language", "Pattern matching, records, structs, and parsing", LanguageDemo.RunAsync)
    ];

    public static async Task<int> Main(string[] args)
    {
        if (args.Length > 1)
        {
            Console.Error.WriteLine("Use one command. Run with --help to see the available commands.");
            return 2;
        }

        var command = args.Length == 0
            ? "all"
            : args[0].TrimStart('-').ToLowerInvariant();

        if (command is "help" or "h")
        {
            PrintHelp();
            return 0;
        }

        if (command == "all")
        {
            foreach (var demo in Demos)
            {
                await RunDemoAsync(demo.Name, demo.Description, demo.Run);
            }

            return 0;
        }

        var matches = Demos.Where(demo => demo.Name == command).ToArray();
        if (matches.Length == 0)
        {
            Console.Error.WriteLine($"Unknown command '{command}'.");
            PrintHelp();
            return 2;
        }

        await RunDemoAsync(matches[0].Name, matches[0].Description, matches[0].Run);
        return 0;
    }

    private static async Task RunDemoAsync(string name, string description, Func<Task> run)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {name.ToUpperInvariant()} | {description} ===");
        await run();
    }

    private static void PrintHelp()
    {
        Console.WriteLine("C# Fieldcraft — runnable learning demonstrations");
        Console.WriteLine("Usage: dotnet run --project src/CSharpFieldcraft -- [command]");
        Console.WriteLine("Commands:");
        Console.WriteLine("  --all       Run every demonstration (default)");

        foreach (var demo in Demos)
        {
            Console.WriteLine($"  --{demo.Name,-10} {demo.Description}");
        }

        Console.WriteLine("  --help      Show this message");
    }
}
