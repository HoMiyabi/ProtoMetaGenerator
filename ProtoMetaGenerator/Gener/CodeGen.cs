using System.IO.Hashing;
using System.Text;

namespace ProtoMetaGenerator;

public static class CodeGen
{
    public const string Tips = "// 本文件为生成的代码，所有修改都会丢失\n";

    public static string GenNetFn(List<MsgMetaItem> list)
    {
        /*
        using Cysharp.Threading.Tasks;
        using Kirara.Manager;

        public static partial class NetFn
        {
            public static async UniTask<RspLogin> ReqLogin(ReqLogin req)
            {
                return (RspLogin)await NetMgr.Instance.session1.CallAsync(ProtoMsgId.ReqLogin, req);
            }
        }
        */

        const string className = "NetFn";
        const string session = "session";

        var sb = new StringBuilder();
        sb.AppendLine(Tips);
        sb.AppendLine("using Cysharp.Threading.Tasks;");
        sb.AppendLine("using Kirara.Manager;");

        sb.AppendLine($"public static partial class {className}");
        sb.AppendLine("{");
        foreach (var info in list)
        {
            if (info.rspName != null)
            {
               sb.AppendLine($"    public static async UniTask<{info.rspName}> {info.name}({info.name} req)");
                sb.AppendLine("    {");
               sb.AppendLine($"        return ({info.rspName})await NetMgr.Instance.{session}.CallAsync(ProtoMsgId.{info.name}, req);");
                sb.AppendLine("    }");
            }
        }
        sb.AppendLine("}");

        return sb.ToString();
    }
}