using System;
using System.Collections.Generic;
using DataStructures;
using NationalInstruments.VisaNS;

namespace AtticusServer
{
    internal sealed class VisaSessions
    {
        private readonly Dictionary<HardwareChannel, MessageBasedSession> visaSessions =
            new Dictionary<HardwareChannel, MessageBasedSession>();

        internal Action<string> GetWriter(HardwareChannel hc, bool flushSerial)
        {
            bool tcp = hc.DeviceName == "TCPIP";
            MessageBasedSession session;
            lock (visaSessions)
            {
                if (!visaSessions.TryGetValue(hc, out session))
                {
                    var manager = ResourceManager.GetLocalManager();
                    var opened = tcp ? manager.Open(hc.ChannelName) :
                        manager.Open(hc.ChannelName, AccessModes.LoadConfig, 100);
                    try
                    {
                        if (tcp)
                        {
                            if (!(opened is TcpipSession) && !(opened is TcpipSocket))
                                throw new InvalidOperationException("Expected a TCP/IP VISA instrument or socket.");
                            session = (MessageBasedSession)opened;
                            session.Timeout = 2500;
                        }
                        else session = (SerialSession)opened;
                        visaSessions.Add(hc, session);
                    }
                    catch
                    {
                        opened.Dispose();
                        throw;
                    }
                }
            }
            return delegate(string command)
            {
                if (tcp && !command.EndsWith("\n") && !command.EndsWith("\r")) command += "\n";
                try
                {
                    session.Write(command);
                    if (!tcp && flushSerial)
                        ((SerialSession)session).Flush(BufferTypes.OutBuffer, false);
                }
                catch
                {
                    lock (visaSessions)
                    {
                        MessageBasedSession cached;
                        if (visaSessions.TryGetValue(hc, out cached) && cached == session)
                            visaSessions.Remove(hc);
                    }
                    session.Dispose();
                    throw;
                }
            };
        }

        internal void Clear()
        {
            lock (visaSessions)
            {
                foreach (var session in visaSessions.Values) session.Dispose();
                visaSessions.Clear();
            }
        }
    }
}
