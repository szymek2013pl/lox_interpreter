using Lox.Lexing;

namespace Lox.Syntax;

public abstract record Stmt
{

    public sealed record Expression(Expr Value) : Stmt;
    public sealed record Print(Expr Value) : Stmt;
    public sealed record Var(Token Name, Expr? Initializer) : Stmt;
    public sealed record Block(List<Stmt> Statements) : Stmt;
    public sealed record If(Expr Condition, Stmt ThenBranch, Stmt? ElseBranch) : Stmt;
    public sealed record While(Expr Condition, Stmt Body) : Stmt;

}