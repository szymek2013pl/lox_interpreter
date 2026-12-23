using Lox.Diagnostics;
using System.Globalization;

namespace Lox.Lexing;

public class Scanner
{

    private readonly string _source;
    private readonly List<Token> _tokens = new List<Token>();
    private readonly ErrorReporter _reporter;
    private readonly static Dictionary<String, TokenType> _keywords = new Dictionary<string, TokenType>
    {

        {"and", TokenType.And},
        {"class", TokenType.Class},
        {"else", TokenType.Else},
        {"false", TokenType.False},
        {"for", TokenType.For},
        {"fun", TokenType.Fun},
        {"if", TokenType.If},
        {"nil", TokenType.Nil},
        {"or", TokenType.Or},
        {"print", TokenType.Print},
        {"return", TokenType.Return},
        {"super", TokenType.Super},
        {"this", TokenType.This},
        {"true", TokenType.True},
        {"var", TokenType.Var},
        {"while", TokenType.While}

    };

    private int _start = 0;
    private int _current = 0;
    private int _line = 1;

    public Scanner(string source, ErrorReporter reporter)
    {

        _source = source;
        _reporter = reporter;


    }

    public IReadOnlyList<Token> ScanTokens()
    {

        while (!IsAtEnd())
        {

            _start = _current;
            ScanToken();

        }

        _tokens.Add(new Token(TokenType.EOF, "", null, _line));
        return _tokens;

    }

    private void ScanToken()
    {

        char c = Advance();
        switch(c)
        {

            case '(':
                AddToken(TokenType.LeftParen);
                break;
            case ')':
                AddToken(TokenType.RightParen);
                break;
            case '{':
                AddToken(TokenType.LeftBrace);
                break;
            case '}':
                AddToken(TokenType.RightBrace);
                break;
            case ',':
                AddToken(TokenType.Comma);
                break;
            case '.':
                AddToken(TokenType.Dot);
                break;
            case '+':
                AddToken(TokenType.Plus);
                break;
            case '-':
                AddToken(TokenType.Minus);
                break;
            case '*':
                AddToken(TokenType.Star);
                break;
            case ';':
                AddToken(TokenType.Semicolon);
                break;
            case '!':
                AddToken(Match('=') ? TokenType.BangEqual : TokenType.Bang);
                break;
            case '=':
                AddToken(Match('=') ? TokenType.EqualEqual : TokenType.Equal);
                break;
            case '>':
                AddToken(Match('=') ? TokenType.GreaterEqual : TokenType.Greater);
                break;
            case '<':
                AddToken(Match('=') ? TokenType.LessEqual : TokenType.Less);
                break;
            case '/':
                if (Match('/'))
                {
                    while (Peek() != '\n' && !IsAtEnd())
                        Advance();
                }
                else 
                    AddToken(TokenType.Slash);
                break;
            case ' ' or '\r' or '\t':
                break;
            case '\n':
                _line++;
                break;
            case '"':
                ScanString();
                break;
            default:
                if (Char.IsAsciiDigit(c))
                    ScanNumber();
                else if (IsAlpha(c))
                    ScanIdentifier();

                else
                    _reporter.Error(_line, "Unexpected character.");
                break;

        }

    }

    private char Advance()
    {

        return _source[_current++];

    }

    private void AddToken(TokenType type)
    {

        AddToken(type, null);

    }

    private void AddToken(TokenType type, object? literal)
    {

        string text = _source[_start.._current];
        _tokens.Add(new Token(type, text, literal, _line));

    }

    private bool Match(char expected)
    {

        if (IsAtEnd())
            return false;

        if (_source[_current] != expected)
            return false;

        _current++;
        return true;

    }

    private char Peek()
    {

        if (IsAtEnd())
            return '\0';
        return _source[_current];

    }

    private char PeekNext()
    {

        if (_current + 1 >= _source.Length)
            return '\0';
        return _source[_current + 1];

    }

    private void ScanString()
    {

        while (Peek() != '"' && !IsAtEnd())
        {

            if (Peek() == '\n')
            {

                _line++;

            }
            Advance();

        }

        if (IsAtEnd())
        {

            _reporter.Error(_line, "Unterminated string.");
            return;

        }

        Advance();
        String value = _source[(_start + 1)..(_current - 1)];
        AddToken(TokenType.String, value);

    }

    private void ScanNumber()
    {

        while (Char.IsAsciiDigit(Peek()))
            Advance();

        if (Peek() == '.' && Char.IsAsciiDigit(PeekNext()))
        {

            Advance();
            while (Char.IsAsciiDigit(Peek()))
                Advance();

        }

        AddToken(TokenType.Number, Double.Parse(_source[_start.._current], CultureInfo.InvariantCulture));

    }

    private void ScanIdentifier()
    {

        while (IsAlphaNumeric(Peek()))
            Advance();

        String pattern = _source[_start.._current];
        if (_keywords.TryGetValue(pattern, out var type))
        {

            AddToken(type);

        }
        else
        {

            AddToken(TokenType.Identifier);

        }

    }

    private bool IsAlpha(char c) { 
    
        return Char.IsAsciiLetter(c) || c == '_';
    
    }

    private bool IsAlphaNumeric(char c)
    {

        return IsAlpha(c) || Char.IsAsciiDigit(c);

    }

    private bool IsAtEnd()
    {

        return _current >= _source.Length;

    }

}
