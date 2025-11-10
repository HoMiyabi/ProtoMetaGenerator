namespace ProtoMetaGenerator;

public class MsgMetaItem
{
    public string name;
    public string? rspName;
    public bool isRsp;

    public MsgMetaItem(string name)
    {
        this.name = name;
    }
}