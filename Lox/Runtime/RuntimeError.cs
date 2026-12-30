using Lox.Lexing;

namespace Lox.Runtime;

public sealed class RuntimeError : Exception
{

    public Token Token { get; }

    public RuntimeError(Token token, string message) : base(message)
    {

        Token = token;

    }

}
