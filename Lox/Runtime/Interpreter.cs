using Lox.Diagnostics;
using Lox.Lexing;
using Lox.Syntax;
using System.Diagnostics;
using System.Globalization;

namespace Lox.Runtime;

public sealed class Interpreter
{

    private readonly ErrorReporter _reporter;
    private LoxEnvironment _environment = new LoxEnvironment();

    public Interpreter(ErrorReporter reporter)
    {

        _reporter = reporter;

    }
    
    private object? Evaluate(Expr expr)
    {

        return expr switch
        {

            Expr.Literal l => l.Value,
            Expr.Grouping g => Evaluate(g.Expression),
            Expr.Unary u => EvaluateUnary(u),
            Expr.Binary b => EvaluateBinary(b),
            Expr.Variable v => _environment.Get(v.Name),
            Expr.Assign a => EvaluateAssign(a),
            Expr.Logical log => EvaluateLogical(log),
            _ => throw new UnreachableException()

        };

    }

    private object? EvaluateUnary(Expr.Unary u)
    {

        object? right = Evaluate(u.Expression);

        switch (u.Operator.Type)
        {

            case TokenType.Minus:
                if (right is double d)
                    return -d;
                break;

            case TokenType.Bang:
                return !IsTruthy(right);

        
        }

        throw new RuntimeError(u.Operator, "Operand must be a number.");

    }

    private object? EvaluateBinary(Expr.Binary b)
    {

        object? left = Evaluate(b.Left);
        object? right = Evaluate(b.Right);

        switch (b.Operator.Type)
        {

            case TokenType.Plus:
                if (left is double ld && right is double rd)
                    return ld + rd;
                if (left is string ls && right is string rs)
                    return ls + rs;
                throw new RuntimeError(b.Operator, "Operands must be two numbers or two strings.");
            case TokenType.EqualEqual:
                return Equals(left, right);
            case TokenType.BangEqual:
                return !Equals(left, right);
            default:
                return EvaluateNumeric(b.Operator, left, right);

        }

    }

    private object? EvaluateNumeric(Token Operator, object? left, object? right)
    {

        if (left is double ld && right is double rd)
        {

            switch (Operator.Type)
            {

                case TokenType.Minus:
                    return ld - rd;
                case TokenType.Star:
                    return ld * rd;
                case TokenType.Slash:
                    return ld / rd;
                case TokenType.Greater:
                    return ld > rd;
                case TokenType.GreaterEqual:
                    return ld >= rd;
                case TokenType.Less:
                    return ld < rd;
                case TokenType.LessEqual:
                    return ld <= rd;

            }

        }

        throw new RuntimeError(Operator, "Operands must be numbers.");

    }

    private object? EvaluateAssign(Expr.Assign a)
    {

        object? value = Evaluate(a.Value);
        _environment.Assign(a.Name, value);
        return value;

    }

    private object? EvaluateLogical(Expr.Logical log)
    {

        object? left = Evaluate(log.Left);

        if (log.Operator.Type == TokenType.Or)
        {

            if (IsTruthy(left))
                return left;
        }
        
        else
        {
            if (!IsTruthy(left))
                return left;

        }

        return Evaluate(log.Right);

    }

    private bool IsTruthy(object? obj)
    {

        if (obj == null)
            return false;
        if (obj is bool b) 
            return b;
        return true;

    }

    public void Interpret(List<Stmt> statements)
    {

        try
        {

            foreach (var statement in statements)
                Execute(statement);

        }

        catch (RuntimeError error)
        {

            _reporter.RuntimeError(error);

        }

    }

    private string Stringify(object? Object)
    {

        if (Object == null)
            return "nil";
        if (Object is double d)
            return d.ToString(CultureInfo.InvariantCulture);

        if (Object is bool b)
        {

            if (b == true)
                return "true";
            else
                return "false";

        }
            
        return Object.ToString() ?? "";

    }

    private void Execute(Stmt statement)
    {

        switch (statement)
        {

            case Stmt.Expression e:
                Evaluate(e.Value);
                break;

            case Stmt.Print p:
                object? Object = Evaluate(p.Value);
                Console.WriteLine(Stringify(Object));
                break;

            case Stmt.Var v:
                object? value = null;
                if (v.Initializer != null)
                    value = Evaluate(v.Initializer);
                _environment.Define(v.Name.Lexeme, value);
                break;

            case Stmt.Block b:
                ExecuteBlock(b.Statements, new LoxEnvironment(_environment));
                break;

            case Stmt.If i:
                if (IsTruthy(Evaluate(i.Condition)))
                    Execute(i.ThenBranch);
                else if (i.ElseBranch != null)
                    Execute(i.ElseBranch);
                break;

            case Stmt.While w:
                while (IsTruthy(Evaluate(w.Condition)))
                    Execute(w.Body);
                break;
            
            default:
                throw new UnreachableException();

        }

    }

    public void ExecuteBlock(List<Stmt> statements, LoxEnvironment environment)
    {

        LoxEnvironment previous = _environment;

        try
        {

            _environment = environment;

            foreach (var statement in statements)
                Execute(statement);

        }

        finally
        {

            _environment = previous;

        }

    }

}