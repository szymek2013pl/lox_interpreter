using Lox.Lexing;

namespace Lox.Runtime;

public sealed class LoxEnvironment
{

    private readonly Dictionary<string, object?> _values = new Dictionary<string, object?>();

    public void Define(string name, object? value)
    {

        _values[name] = value;

    }

    public object? Get(Token name) { 
    
        if (_values.ContainsKey(name.Lexeme))
            return _values[name.Lexeme];

        throw new RuntimeError(name, $"Undefined variable '{name.Lexeme}'.");

    }

    public void Assign(Token name, object? value)
    {

        if (_values.ContainsKey(name.Lexeme))
        {

            _values[name.Lexeme] = value;
            return;

        }

        throw new RuntimeError(name, $"Undefined variable '{name.Lexeme}'.");

    }

}
