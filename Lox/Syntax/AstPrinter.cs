using System.Diagnostics;
using System.Globalization;

namespace Lox.Syntax;

public class AstPrinter
{

    public string Print(Expr expr)
    {

        return expr switch
        {

            Expr.Literal l => FormatLiteral(l),
            Expr.Grouping g => $"(group {Print(g.Expression)})",
            Expr.Binary b => $"({b.Operator.Lexeme} {Print(b.Left)} {Print(b.Right)})",
            Expr.Unary u => $"({u.Operator.Lexeme} {Print(u.Expression)})",
            _ => throw new UnreachableException()

        };


    }

    private string FormatLiteral(Expr.Literal l)
    {

        if (l.Value == null)
            return "nil";
        
        else if (l.Value is double d)
            return d.ToString(CultureInfo.InvariantCulture);
     
        return l.Value.ToString() ?? "";

    }

}