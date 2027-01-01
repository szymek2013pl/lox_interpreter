using Lox.Diagnostics;
using Lox.Lexing;

namespace Lox.Syntax;

public sealed class Parser
{

    private sealed class ParseError : Exception { }

    private readonly IReadOnlyList<Token> _tokens;
    private int _current = 0;
    private readonly ErrorReporter _reporter;

    public Parser(IReadOnlyList<Token> tokens,  ErrorReporter reporter)
    {

        _tokens = tokens;
        _reporter = reporter;

    }

    private Expr Expression()
    {

        return Assignment();

    }

    private Expr Equality()
    {

        Expr expr = Comparison();

        while (Match(TokenType.BangEqual, TokenType.EqualEqual))
        {

            Token Operator = Previous();
            Expr right = Comparison();
            expr = new Expr.Binary(expr, Operator, right);

        }

        return expr;

    }

    private Expr Comparison()
    {

        Expr expr = Term();

        while (Match(TokenType.Greater, TokenType.GreaterEqual, TokenType.Less,  TokenType.LessEqual))
        {

            Token Operator = Previous();
            Expr right = Term();
            expr = new Expr.Binary(expr, Operator, right);

        }

        return expr;

    }

    private Expr Term()
    {

        Expr expr = Factor();

        while (Match(TokenType.Minus, TokenType.Plus))
        {

            Token Operator = Previous();
            Expr right = Factor();
            expr = new Expr.Binary(expr, Operator, right);

        }

        return expr;

    }

    private Expr Factor()
    {

        Expr expr = Unary();

        while (Match(TokenType.Star, TokenType.Slash))
        {

            Token Operator = Previous();
            Expr right = Unary();
            expr = new Expr.Binary(expr, Operator, right);

        }

        return expr;

    }

    private Expr Unary()
    {

        if (Match(TokenType.Bang, TokenType.Minus))
        {

            Token Operator = Previous();
            Expr right = Unary();
            return new Expr.Unary(Operator, right);

        }

        return Primary();

    }

    private Expr Primary()
    {

        if (Match(TokenType.True))
            return new Expr.Literal(true);
        if (Match(TokenType.False))
            return new Expr.Literal(false);
        if (Match(TokenType.Nil))
            return new Expr.Literal(null);
        if (Match(TokenType.Number, TokenType.String))
            return new Expr.Literal(Previous().Literal);

        if (Match(TokenType.LeftParen))
        {

            Expr expr = Expression();
            Consume(TokenType.RightParen, "Expect ')' after expression.");
            return new Expr.Grouping(expr);

        }

        if (Match(TokenType.Identifier))
            return new Expr.Variable(Previous());
        
        throw Error(Peek(), "Expect expression.");

    }

    private void Synchronize()
    {

        Advance();

        while (!IsAtEnd())
        {

            if (Previous().Type == TokenType.Semicolon)
                return;

            switch (Peek().Type)
            {

                case TokenType.Class:
                case TokenType.Fun:
                case TokenType.Var:
                case TokenType.For:
                case TokenType.If:
                case TokenType.While:
                case TokenType.Print:
                case TokenType.Return:
                    return;

            }

            Advance();

        }

    }

    public List<Stmt> Parse()
    {

        List<Stmt> statements = new List<Stmt>();

        while (!IsAtEnd())
        {

            Stmt? statement = Declaration();
            if (statement != null)
                statements.Add(statement);

        }

        return statements;

    }

    private bool Match(params TokenType[] types)
    {

        foreach (var type in types)
        {

            if (Check(type))
            {

                Advance();
                return true;

            }

        }

        return false;

    }

    private bool Check(TokenType type)
    {

        if (IsAtEnd())
            return false;

        if (Peek().Type == type)
            return true;

        return false;

    }

    private Token Advance()
    {

        if (!IsAtEnd())
            _current++;
        
        return Previous();

    }

    private bool IsAtEnd()
    {

        return Peek().Type == TokenType.EOF;

    }
    
    private Token Peek()
    {

        return _tokens[_current];

    }

    private Token Previous()
    {

        return _tokens[_current - 1];

    }

    private Token Consume(TokenType type, string message)
    {

        if (Check(type))
            return Advance();

        throw Error(Peek(), message);

    }
     
    private ParseError Error(Token token, string message)
    {

        _reporter.Error(token, message);
        return new ParseError();

    }

    private Stmt Statement()
    {

        if (Match(TokenType.Print))
            return PrintStatement();
        if (Match(TokenType.LeftBrace))
            return new Stmt.Block(Block());
        if (Match(TokenType.If))
            return IfStatement();
        if (Match(TokenType.While))
            return WhileStatement();
        if (Match(TokenType.For))
            return ForStatement();

        return ExpressionStatement();

    }

    private Stmt PrintStatement()
    {

        Expr value = Expression();
        Consume(TokenType.Semicolon, "Expect ';' after value.");
        return new Stmt.Print(value);

    }

    private Stmt ExpressionStatement()
    {

        Expr value = Expression();
        Consume(TokenType.Semicolon, "Expect ';' after expression.");
        return new Stmt.Expression(value);

    }

    private Stmt IfStatement()
    {

        Consume(TokenType.LeftParen, "Expect '(' after 'if'.");
        Expr condition = Expression();
        Consume(TokenType.RightParen, "Expect ')' after if condition.");

        Stmt thenBranch = Statement();
        Stmt? elseBranch = null;
        if (Match(TokenType.Else))
            elseBranch = Statement();

        return new Stmt.If(condition, thenBranch, elseBranch);

    }

    private Stmt WhileStatement()
    {

        Consume(TokenType.LeftParen, "Expect '(' after 'while'.");
        Expr condition = Expression();
        Consume(TokenType.RightParen, "Expect ')' after condition.");
        Stmt body = Statement();

        return new Stmt.While(condition, body);

    }

    private Stmt ForStatement()
    {

        Consume(TokenType.LeftParen, "Expect '(' after 'for'.");
        Stmt? initializer;
        if (Match(TokenType.Semicolon))
            initializer = null;
        else if (Match(TokenType.Var))
            initializer = VarDeclaration();
        else
            initializer = ExpressionStatement();

        Expr? condition = null;
        if (!Check(TokenType.Semicolon))
            condition = Expression();
        Consume(TokenType.Semicolon, "Expect ';' after loop condition.");

        Expr? increment = null;
        if (!Check(TokenType.RightParen))
            increment = Expression();
        Consume(TokenType.RightParen, "Expect ')' after for clauses.");

        Stmt body = Statement();

        if (increment != null)
        {

            body = new Stmt.Block(new List<Stmt> { body, new Stmt.Expression(increment) });

        }

        if (condition == null)
            condition = new Expr.Literal(true);
        body = new Stmt.While(condition, body);

        if (initializer != null)
            body = new Stmt.Block(new List<Stmt> { initializer, body });
        
        return body;

    }

    private Stmt? Declaration()
    {

        try
        {

            if (Match(TokenType.Var))
                return VarDeclaration();
            return Statement();

        }

        catch (ParseError)
        {

            Synchronize();
            return null;

        }

    }

    private Stmt VarDeclaration()
    {

        Token name = Consume(TokenType.Identifier, "Expect variable name.");

        Expr? initializer = null;
        if (Match(TokenType.Equal))
            initializer = Expression();

        Consume(TokenType.Semicolon, "Expect ';' after variable declaration.");
        return new Stmt.Var(name, initializer);

    }

    private Expr Assignment()
    {

        Expr expression = Or();

        if (Match(TokenType.Equal))
        {

            Token equals = Previous();
            Expr value = Assignment();

            if (expression is Expr.Variable v)
            {

                Token name = v.Name;
                return new Expr.Assign(name, value);

            }

            Error(equals, "Invalid assignment target.");

        }

        return expression;

    }

    private List<Stmt> Block()
    {

        List<Stmt> statements = new List<Stmt>();

        while (!Check(TokenType.RightBrace) && !IsAtEnd())
        {

            Stmt? statement = Declaration();
            if (statement != null)
                statements.Add(statement);

        }

        Consume(TokenType.RightBrace, "Expect '}' after block.");
        return statements;

    }

    private Expr Or()
    {

        Expr expression = And();

        while (Match(TokenType.Or))
        {

            Token op = Previous();
            Expr right = And();
            expression = new Expr.Logical(expression, op, right);

        }

        return expression;

    }

    private Expr And()
    {

        Expr expression = Equality();

        while (Match(TokenType.And))
        {

            Token op = Previous();
            Expr right = Equality();
            expression = new Expr.Logical(expression, op, right);

        }

        return expression;

    }

}
