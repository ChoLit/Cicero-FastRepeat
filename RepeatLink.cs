using System;
using DataStructures;
namespace CiceroRepeat
{
    // Optional endpoint on the existing remoting channel. No changes to DataStructures.
    public abstract class RepeatLink : MarshalByRefObject
    {
        public const string Route = "CiceroRepeatV4";
        public override object InitializeLifetimeService() { return null; }
        public abstract bool Enabled();
        // A null sequence requests the last completed shot, never the current settings.
        public abstract string SelectSequence(long timestamp, int iteration, string previous, SequenceData full);
        // 1 = confirmed, 0 = normal client wait, 2 = awaiting master, -1 = invalid/failed.
        public abstract int Completion(string ticket);
    }
}
