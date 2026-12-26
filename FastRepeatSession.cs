using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using DataStructures;
using CiceroRepeat;

namespace WordGenerator
{
    internal sealed class FastRepeatSession
    {
        // Serialize all sequence fields, but ignore List capacity and edit counter.
        // Each loop expansion/removal changes this counter without changing output.
        sealed class Steps : ISerializationSurrogate
        {
            public void GetObjectData(object obj, SerializationInfo info, StreamingContext ctx)
            {
                info.AddValue("ordered", ((List<TimeStep>)obj).ToArray());
            }
            public object SetObjectData(object obj, SerializationInfo info, StreamingContext ctx, ISurrogateSelector selector)
            { throw new NotSupportedException(); }
        }

        internal static byte[] Snapshot(SequenceData s)
        {
            var selector = new SurrogateSelector();
            var ctx = new StreamingContext(StreamingContextStates.Persistence);
            selector.AddSurrogate(typeof(List<TimeStep>), ctx, new Steps());
            using (var ms = new MemoryStream())
            {
                new BinaryFormatter(selector, ctx).Serialize(ms, s);
                return ms.ToArray();
            }
        }

        private string address, ticket;
        private RepeatLink link;
        private byte[] previous;
        private bool unavailable;

        internal bool Active { get { return ticket != null; } }

        internal bool Select(ServerManager servers, DateTime stamp, int iteration, SequenceData expanded, Action<string> log)
        {
            if (unavailable || servers.ConnectedServersCount != 1)
            {
                ticket = null;
                return false;
            }
            string target = null;
            foreach (ServerInfo si in servers.Servers)
                if (servers.isServerConnected(si)) target = si.ServerAddress;
            if (String.IsNullOrEmpty(target)) { ticket = null; return false; }
            try
            {
                if (link == null || address != target)
                {
                    ticket = null;
                    address = target;
                    link = (RepeatLink)Activator.GetObject(typeof(RepeatLink),
                        "tcp://" + target + ":5678/" + RepeatLink.Route);
                    if (!Timed(() => link.Enabled(),4000)) { unavailable = true; return false; }
                }
                return SelectCore(link,stamp,iteration,expanded,log);
            }
            catch (TimeoutException) { throw; }
            catch (Exception e)
            {
                log("Fast repeat unavailable, using normal upload: " + e.Message);
                unavailable = true;
                ticket = null;
                return false;
            }
        }

        internal bool SelectCore(RepeatLink service, DateTime stamp, int iteration, SequenceData expanded, Action<string> log)
        {
            var current = Snapshot(expanded);
            string prior = ticket;
            string next = null;
            if (ticket != null && previous != null && Same(previous,current))
                next = Timed(() => service.SelectSequence(stamp.Ticks,iteration,prior,null),4000);
            bool reused = !String.IsNullOrEmpty(next);
            if (!reused) next = Timed(() => service.SelectSequence(stamp.Ticks,iteration,null,expanded),4000);
            ticket = String.IsNullOrEmpty(next) ? null : next;
            previous = current;
            if (ticket != null) log(reused ? "Fast repeat: sequence upload skipped." : "Fast repeat: full sequence sent.");
            return ticket != null;
        }

        private static bool Same(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        private static T Timed<T>(Func<T> query, int milliseconds)
        {
            IAsyncResult pending = query.BeginInvoke(null, null);
            using (var wait = pending.AsyncWaitHandle)
            {
                if (!wait.WaitOne(milliseconds)) throw new TimeoutException("Repeat service timed out");
                return query.EndInvoke(pending);
            }
        }

        internal int Completion()
        {
            string current = ticket;
            try { return Timed(() => link.Completion(current),3000); }
            catch (Exception) { return -1; }
        }
        // The original logger uses seconds. Avoid losing shots when a cycle drops below one second.
        internal static string SaveCollision(RunLog record)
        {
            var settings = record.RunSettings;
            string dir = Path.Combine(DataStructures.UtilityClasses.NamingFunctions.get_fileDirectory(settings), "RunLogs");
            string stem = DataStructures.UtilityClasses.NamingFunctions.get_fileStamp(record.RunSequence,settings,record.RunTime);
            string path = Path.Combine(dir,stem + "-" + record.RunTime.ToString("fffffff") + "-" + Guid.NewGuid().ToString("N").Substring(0,8) + ".clg");
            using (var stream = new FileStream(path,FileMode.CreateNew,FileAccess.Write))
                new BinaryFormatter().Serialize(stream,record);
            return path;
        }
    }
}
