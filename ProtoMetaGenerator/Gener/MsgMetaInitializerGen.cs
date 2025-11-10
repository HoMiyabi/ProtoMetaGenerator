using Scriban;
using Scriban.Runtime;

namespace ProtoMetaGenerator;

public static class MsgMetaInitializerGen
{
    private const string TemplateString =
        CodeGen.Tips +
        """
        using System;
        using System.Collections.Generic;
        public static class MsgMetaInitializer
        {
            public static MsgMeta Init(this MsgMeta meta)
            {
                meta.items = new[]
                {
                    {{~ for item in list ~}}
                    new MsgMetaItem(MsgCmdId.{{ item.name }}, {{ item.name }}.Parser, {{ item.isRsp }}),
                    {{~ end ~}}
                };
            
                meta.cmdIdToItem = new Dictionary<uint, MsgMetaItem>
                {
                    {{~ for item in list ~}}
                    {MsgCmdId.{{ item.name }}, meta.items[{{ for.index }}]},
                    {{~ end ~}}
                };

                meta.typeToItem = new Dictionary<Type, MsgMetaItem>
                {
                    {{~ for item in list ~}}
                    {typeof({{ item.name }}), meta.items[{{ for.index }}]},
                    {{~ end ~}}
                };
                
                return meta;
            }
        }
        """;

    private static readonly Template template = Template.Parse(TemplateString);

    private static object GetModel(List<MsgMetaItem> meta)
    {
        var list = new List<ScriptObject>();
        foreach (var item in meta)
        {
            list.Add(new ScriptObject
            {
                ["name"] = item.name,
                ["isRsp"] = item.isRsp ? "true" : "false",
            });
        }
        return new
        {
            list
        };
    }

    public static string Gen(List<MsgMetaItem> meta)
    {
        var model = GetModel(meta);
        return template.Render(model);
    }
}