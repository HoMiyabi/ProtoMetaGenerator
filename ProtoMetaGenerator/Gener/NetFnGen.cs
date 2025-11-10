using Scriban;
using Scriban.Runtime;

namespace ProtoMetaGenerator;

public static class NetFnGen
{
    private const string TemplateString =
        CodeGen.Tips +
        """
        using Cysharp.Threading.Tasks;
        using Kirara.Manager;
        public static partial class NetFn
        {
            {{~ for item in list ~}}
            public static UniTask<{{ item.rspName }}> {{ item.name }}({{ item.name }} req)
            {
                return {{ methodName }}<{{ item.rspName }}>(MsgCmdId.{{ item.name }}, req);
            }
            {{~ end ~}}
        }
        """;

    private static Template template = Template.Parse(TemplateString);

    private static object GetModel(List<MsgMetaItem> meta)
    {
        var list = new List<ScriptObject>();
        foreach (var item in meta)
        {
            if (item.rspName != null)
            {
                list.Add(new ScriptObject
                {
                    ["name"] = item.name,
                    ["rspName"] = item.rspName
                });
            }
        }
        return new ScriptObject
        {
            ["list"] = list,
            ["methodName"] = "CallAsync"
        };
    }

    public static string Gen(List<MsgMetaItem> meta)
    {
        var model = GetModel(meta);
        return template.Render(model);
    }
}