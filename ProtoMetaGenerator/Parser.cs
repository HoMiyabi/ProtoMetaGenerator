using System.Text;

namespace ProtoMetaGenerator;

public class Parser
{
    private string s;
    private int _idx = 0;
    private int row = 1;
    private int col = 0;

    public Parser(string s)
    {
        this.s = s;
    }

    private void MoveNext()
    {
        if (_idx < s.Length)
        {
            char c = s[_idx];
            if (c == '\n')
            {
                row++;
                col = 0;
            }
            else
            {
                col++;
            }
            _idx++;
        }
        else
        {
            throw new Exception($"{row}:{col}");
        }
    }

    private void MoveNextLine()
    {
        if (IsEnd) return;
        while (Valid)
        {
            if (Current == '\n')
            {
                MoveNext();
                return;
            }
            MoveNext();
        }
    }

    private char Current => s[_idx];
    private bool Valid => _idx < s.Length;
    private bool IsEnd => _idx >= s.Length;

    public List<MsgMetaItem> Parse()
    {
        List<MsgMetaItem> list = [];
        while (Valid)
        {
            if (s.AsSpan(_idx).StartsWith("message"))
            {
                list.Add(ParseMsg());
            }
            MoveNextLine();
        }

        // 第二次遍历，设置isRsp
        var hashSet = new HashSet<string>();
        foreach (var info in list)
        {
            if (info.rspName != null)
            {
                hashSet.Add(info.rspName);
            }
        }
        foreach (var info in list)
        {
            if (hashSet.Contains(info.name))
            {
                info.isRsp = true;
            }
        }

        return list;
    }

    private MsgMetaItem ParseMsg()
    {
        NextToken("message");
        string name = NextToken();
        var info = new MsgMetaItem(name);
        string tk = NextToken();
        if (tk == "//@")
        {
            NextToken("Rsp");
            NextToken("=");
            info.rspName = NextToken();
        }
        return info;
    }

    private void SkipEmpty()
    {
        while (Valid && char.IsWhiteSpace(Current))
        {
            MoveNext();
        }
    }

    private string ParseStringToken()
    {
        var sb = new StringBuilder();
        while (Valid && !char.IsWhiteSpace(Current))
        {
            sb.Append(Current);
            MoveNext();
            if (sb.Equals("//@"))
            {
                break;
            }
        }
        return sb.ToString();
    }

    private string NextToken()
    {
        SkipEmpty();
        if (IsEnd)
        {
            Throw("非预期到达文件尾");
        }
        string token = ParseStringToken();
        return token;
    }

    private string NextToken(string expected)
    {
        SkipEmpty();
        if (IsEnd)
        {
            Throw($"预期{expected}，但到达文件尾");
        }
        string token = ParseStringToken();
        if (token != expected)
        {
            Throw($"预期{expected}，但实际为{token}");
        }
        return token;
    }

    private void Throw(string message)
    {
        throw new Exception($"[{row}, {col}]: {message}");
    }
}