using System;
using System.Collections.Generic;
using System.IO;


using DataStructures;

namespace AtticusServer
{
    // One completed generation only. All DAQ tasks and instrument commands remain per shot.
    public sealed class SampleCache
    {
        const long Budget = 128L * 1024 * 1024;
        readonly Dictionary<string, Array> buffers = new Dictionary<string, Array>();
        Inputs key;
        bool ready;
        public bool Active { get { return key != null; } }
        long bytes;
        int hits, generated, skipped;

        // Compare values used by the NI compilers. Remoting rebuilds dictionaries,
        // object IDs and list capacities, even when the samples are identical.
        internal sealed class Inputs
        {
            internal byte[] timing, analog, digital, hardware;
        }

        static byte[] Digest(Action<BinaryWriter> write)
        {
            using (var hash = System.Security.Cryptography.SHA256.Create())
            using (var sink = new System.Security.Cryptography.CryptoStream(Stream.Null, hash,
                       System.Security.Cryptography.CryptoStreamMode.Write))
            using (var writer = new BinaryWriter(sink))
            {
                write(writer);
                writer.Flush();
                sink.FlushFinalBlock();
                return hash.Hash;
            }
        }

        static void Parameter(BinaryWriter w, DimensionedParameter p)
        {
            w.Write(p != null);
            if (p != null) w.Write(p.getBaseValue());
        }

        static void Parameters(BinaryWriter w, List<DimensionedParameter> values)
        {
            w.Write(values == null ? -1 : values.Count);
            if (values != null) foreach (var p in values) Parameter(w, p);
        }

        sealed class AnalogInputs
        {
            readonly Dictionary<AnalogGroup,int> groups = new Dictionary<AnalogGroup,int>();
            readonly Dictionary<Waveform,int> waves = new Dictionary<Waveform,int>();
            readonly List<Variable> variables;
            readonly BinaryWriter w;
            internal AnalogInputs(BinaryWriter writer, List<Variable> vars) { w = writer; variables = vars; }

            bool First<T>(T obj, Dictionary<T,int> ids) where T : class
            {
                if (obj == null) { w.Write(0); return false; }
                int id;
                if (ids.TryGetValue(obj, out id)) { w.Write(id); return false; }
                id = ids.Count + 1;
                ids.Add(obj, id);
                w.Write(-id);
                return true;
            }

            internal void Group(AnalogGroup group)
            {
                if (!First(group, groups)) return;
                Parameter(w, group.TimeResolution);
                w.Write(group.ChannelDatas.Count);
                foreach (int id in new SortedSet<int>(group.ChannelDatas.Keys))
                {
                    var channel = group.ChannelDatas[id];
                    w.Write(id);
                    w.Write(channel != null);
                    if (channel == null) continue;
                    w.Write(channel.ChannelEnabled);
                    w.Write(channel.ChannelWaveformIsCommon);
                    Wave(channel.waveform);
                }
            }

            internal void Wave(Waveform wave)
            {
                if (!First(wave, waves)) return;
                w.Write(wave.WaveformName ?? "");
                w.Write(wave.interpolationType.ToString());
                Parameter(w, wave.WaveformDuration);
                Parameters(w, wave.XValues);
                Parameters(w, wave.YValues);
                Parameters(w, wave.ExtraParameters);
                string equation = wave.EquationString ?? "";
                w.Write(equation);
                if (equation.Length != 0)
                    foreach (Variable v in variables)
                        if (!String.IsNullOrEmpty(v.VariableName) &&
                            equation.IndexOf(v.VariableName, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            w.Write(true);
                            w.Write(v.VariableName);
                            w.Write(v.VariableValue);
                        }
                w.Write(false);
                w.Write(wave.WaveformCombiners.Count);
                foreach (var op in wave.WaveformCombiners) w.Write((int)op);
                w.Write(wave.ReferencedWaveforms.Count);
                foreach (var child in wave.ReferencedWaveforms) Wave(child);
            }
        }

        static void WriteDigital(BinaryWriter w, TimeStep step)
        {
            var data = step.DigitalData;
            w.Write(data == null ? -1 : data.Count);
            if (data == null) return;
            // Preserve the processing order of pulse edges in the variable clock compiler.
            foreach (int id in data.Keys)
            {
                var point = data[id];
                w.Write(id);
                w.Write(point != null);
                if (point == null) continue;
                w.Write(point.DigitalContinue);
                w.Write(point.getValue());
                var pulse = point.DigitalPulse;
                w.Write(pulse != null);
                if (pulse == null) continue;
                w.Write(pulse.PulseValue);
                w.Write((int)pulse.startCondition);
                w.Write((int)pulse.endCondition);
                w.Write(pulse.startDelayEnabled);
                w.Write(pulse.endDelayEnabled);
                w.Write(pulse.startDelayed);
                w.Write(pulse.endDelayed);
                Parameter(w, pulse.startDelay);
                Parameter(w, pulse.endDelay);
                Parameter(w, pulse.pulseDuration);
            }
        }

        internal static void Channels(BinaryWriter w, Dictionary<int, HardwareChannel> used,
                                      Dictionary<int, LogicalChannel> logical)
        {
            w.Write(used.Count);
            foreach (int id in new SortedSet<int>(used.Keys))
            {
                var hc = used[id];
                var lc = logical[id];
                w.Write(id);
                w.Write(hc.ServerName ?? "");
                w.Write(hc.DeviceName ?? "");
                w.Write(hc.ChannelName ?? "");
                w.Write(lc.TogglingChannel);
                w.Write(lc.overridden);
                if (lc.overridden) { w.Write(lc.digitalOverrideValue); w.Write(lc.analogOverrideValue); }
            }
        }

        internal static Inputs Snapshot(SequenceData seq, int masterHz = 0, Action<BinaryWriter> hardware = null)
        {
            var result = new Inputs();
            result.timing = Digest(w => {
                w.Write(seq.TimeSteps.Count);
                foreach (var step in seq.TimeSteps)
                {
                    w.Write(step.StepEnabled);
                    Parameter(w, step.StepDuration);
                }
            });
            result.digital = Digest(w => {
                foreach (var step in seq.TimeSteps) WriteDigital(w, step);
            });
            result.analog = Digest(w => {
                w.Write(System.Globalization.CultureInfo.CurrentCulture.Name);
                var inputs = new AnalogInputs(w, seq.Variables);
                foreach (var step in seq.TimeSteps) inputs.Group(step.AnalogGroup);
                w.Write(seq.CommonWaveforms.Count);
                foreach (var wave in seq.CommonWaveforms) inputs.Wave(wave);
            });
            result.hardware = Digest(w => {
                w.Write(masterHz);
                if (hardware != null) hardware(w);
            });
            return result;
        }

        static bool Equal(byte[] a, byte[] b)
        {
            return System.Linq.Enumerable.SequenceEqual(a, b);
        }

        string reason;
        readonly Dictionary<string,int> lengths = new Dictionary<string,int>();
        internal int Length(string id, Func<int> calculate)
        {
            int value;
            lock (buffers) if (lengths.TryGetValue(id, out value)) return value;
            value = calculate();
            lock (buffers) if (Active) lengths[id] = value;
            return value;
        }

        internal void Reset()
        {
            buffers.Clear();
            lengths.Clear();
            ready = false;
            key = null;
            bytes = 0;
        }

        internal void Begin(Inputs next)
        {
            var changes = new List<string>();
            if (key == null) changes.Add("cold");
            else if (!ready) changes.Add("previous build incomplete");
            else
            {
                if (!Equal(key.timing,next.timing)) changes.Add("duration/enabled");
                if (!Equal(key.digital,next.digital)) changes.Add("digital/pulses");
                if (!Equal(key.analog,next.analog)) changes.Add("analog/waveforms");
                if (!Equal(key.hardware,next.hardware)) changes.Add("mapping/clock/override");
            }
            reason = changes.Count == 0 ? "unchanged" : String.Join(", ",changes);
            if (changes.Count != 0) Reset();
            key = next;
            ready = false;
            hits = generated = skipped = 0;
        }

        internal bool Unchanged { get { return Active && reason == "unchanged"; } }
        internal bool FullHit { get { return Unchanged && hits > 0 && generated == 0; } }
        internal string Complete()
        {
            ready = true;
            return String.Format("NI sample cache: reused {0}, generated {1}, over budget {2}, stored {3} bytes. Inputs: {4}.", hits, generated, skipped, bytes, reason);
        }

        internal T Find<T>(string id) where T : class
        {
            lock (buffers)
            {
                Array value;
                if (buffers.TryGetValue(id, out value)) { hits++; return (T)(object)value; }
                return null;
            }
        }

        internal void Store(string id, Array value)
        {
            lock (buffers)
            {
                if (key == null) return;
                generated++;
                int size = Buffer.ByteLength(value);
                if (bytes + size > Budget) { skipped++; return; }
                buffers.Add(id, value);
                bytes += size;
            }
        }
    }
}





