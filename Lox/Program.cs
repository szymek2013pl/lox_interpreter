using Lox.Diagnostics;
using Lox.Lexing;
using Lox.Syntax;

class Program {

    private static readonly ErrorReporter _reporter = new ErrorReporter();
    
    static void Main(string[] args)
    {

        if (args.Length == 0)
        {

            RunPrompt();

        }

        else if (args.Length == 1)
        {

            RunFile(args[0]);

        }

        else if (args.Length > 1)
        {

            Console.Error.WriteLine("Usage: jlox");
            Environment.Exit(64);

        }

    }

    private static void Run(string source)
    {

        Scanner scanner = new Scanner(source, _reporter);
        IReadOnlyList<Token> tokens = scanner.ScanTokens();

        Parser parser = new Parser(tokens, _reporter);
        Expr? expression = parser.Parse();

        if (_reporter.HadError || expression == null)
            return;

        Console.WriteLine(new AstPrinter().Print(expression));

    }

    private static void RunPrompt()
    {

        while (true)
        {

            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null)
                break;
            Run(line);
            _reporter.Reset();

        } 

    }

    private static void RunFile(string path)
    {

        if (string.IsNullOrWhiteSpace(path))
        {

            Console.Error.WriteLine("The given path is empty...");
            Environment.Exit(64);

        }

        string text;
        try
        {

            text = File.ReadAllText(path);

        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { 
        
            Console.Error.WriteLine(ex.Message);
            Environment.Exit(66);
            return;
        
        }

        Run(text);
        if (_reporter.HadError)
            Environment.Exit(65);

    }


}