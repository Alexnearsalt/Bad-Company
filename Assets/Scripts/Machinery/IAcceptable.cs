public interface IAcceptable
{
    bool CanAccept(ItemInfo item);
    void AcceptItem(ItemInfo item);
}
