using System.Text;
using CommandLine;

namespace ProtoMetaGenerator;

internal static class Program
{
    private class Options
    {
        [Option('i', "input", Required = true, HelpText = "Proto文件路径")]
        public string protoFilePath { get; set; }

        [Option('s', "server", Required = true, HelpText = "服务端输出路径")]
        public string serverPath { get; set; }

        [Option('c', "client", Required = true, HelpText = "客户端输出路径")]
        public string clientPath { get; set; }
    }

    private static void Main(string[] args)
    {
        CommandLine.Parser.Default.ParseArguments<Options>(args)
            .WithParsed(Run)
            .WithNotParsed(HandleParseError);
    }

    private static void Run(Options options)
    {
        string protoFilePath = options.protoFilePath;
        string serverPath = options.serverPath;
        string clientPath = options.clientPath;
        string s = File.ReadAllText(protoFilePath, Encoding.UTF8);

        var parser = new Parser(s);
        var list = parser.Parse();

        string msgCmdId = MsgCmdIdGen.Gen(list);
        string msgMeta = MsgMetaInitializerGen.Gen(list);
        string netFn = NetFnGen.Gen(list);

        File.WriteAllText(Path.Join(serverPath, "MsgCmdId.g.cs"), msgCmdId, Encoding.UTF8);
        File.WriteAllText(Path.Join(serverPath, "MsgMetaInitializer.g.cs"), msgMeta, Encoding.UTF8);

        File.WriteAllText(Path.Join(clientPath, "MsgCmdId.g.cs"), msgCmdId, Encoding.UTF8);
        File.WriteAllText(Path.Join(clientPath, "MsgMetaInitializer.g.cs"), msgMeta, Encoding.UTF8);
        File.WriteAllText(Path.Join(clientPath, "NetFn.g.cs"), netFn, Encoding.UTF8);

        Console.WriteLine("生成完成");
    }

    private static void HandleParseError(IEnumerable<Error> errs)
    {
        Console.WriteLine("Usage: ProtoMetaGenerator.exe -i <proto_file> -c <client_path> -s <server_path>");
    }
}