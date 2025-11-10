using System.IO.Hashing;
using System.Text;
using Scriban;
using Scriban.Runtime;

namespace ProtoMetaGenerator;

public static class MsgCmdIdGen
{
    private const string TemplateString =
        CodeGen.Tips +
        """
        public static class MsgCmdId
        {
            {{~ for item in list ~}}
            public const uint {{item.name}} = {{item.value}};
            {{~ end ~}}
        }
        """;

    private static readonly Template template = Template.Parse(TemplateString);

    private static List<ScriptObject> GetModel(List<MsgMetaItem> list)
    {
        var ans = new List<ScriptObject>();
        var set = new HashSet<uint>();

        foreach (var data in list)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data.name);
            uint h = XxHash32.HashToUInt32(bytes, 0);
            if (!set.Add(h))
            {
                throw new Exception($"重复的cmdId, name: {data.name}, cmdId: {h}");
            }
            ans.Add(new ScriptObject
            {
                {"name", data.name},
                {"value", h}
            });
        }
        return ans;
    }

    public static string Gen(List<MsgMetaItem> meta)
    {
        var list = GetModel(meta);
        return template.Render(new
        {
            list
        });
    }
}