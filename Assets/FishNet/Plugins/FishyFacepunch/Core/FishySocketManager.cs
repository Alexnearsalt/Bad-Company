using Steamworks;
using Steamworks.Data;
using System;

public class FishySocketManager : SocketManager
{
    public Action<Connection, IntPtr, int> ForwardMessage;

    public override void OnMessage(Steamworks.Data.Connection connection, NetIdentity identity, IntPtr data, int size, long messageNum, long recvTime,
        int channel)
    {
        base.OnMessage(connection, identity, data, size, messageNum, recvTime, channel);
    }
}