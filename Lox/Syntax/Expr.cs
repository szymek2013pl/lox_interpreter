using Lox.Lexing;
using System.Security.AccessControl;

namespace Lox.Syntax;

public abstract record Expr
{

    public sealed record Literal(object? Value) : Expr;
    public sealed record Grouping(Expr Expression) : Expr;
    public sealed record Unary(Token Operator, Expr Expression) : Expr;
    public sealed record Binary(Expr Left, Token Operator, Expr Right) : Expr;
    public sealed record Variable(Token Name) : Expr;
    public sealed record Assign(Token Name, Expr Value) : Expr;
    public sealed record Logical(Expr Left, Token Operator, Expr Right) : Expr;

}
