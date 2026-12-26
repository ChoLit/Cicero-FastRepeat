using System;
using System.Collections.Generic;
using DataStructures;
using AtticusServer;
class Test {
 static void Check(bool ok, string what){if(!ok)throw new Exception(what);Console.WriteLine("PASS "+what);}
 static SequenceData Seq(double shot){
 var s=new SequenceData();
 s.ListIterationNumber=(int)shot;s.TimeSteps.Add(new TimeStep("Test"));
 s.Variables.Add(new Variable{VariableName="ShotIndex",VariableValue=shot});
 s.CommonWaveforms.Add(new Waveform("TestWave"));
 return s;}
 static void Main(){try{Run();}catch(Exception e){Console.WriteLine(e);Environment.Exit(1);}} static void Repeat(){
 var c=new SampleCache();
 var rows=new Array[]{new byte[4370304],new double[8,1552],new double[8,1552],new double[5,1552],new byte[4,1552]};
 var mapping=new Dictionary<int,HardwareChannel>();
 var logical=new Dictionary<int,LogicalChannel>();
 logical[1]=new LogicalChannel();
 var names=new[]{"variable clock","AO:Dev1:1552","AO:Dev2:1552","AO:Dev5:1552","DO:Dev3:1552"};
 int lengths=0;
 for(int i=0;i<6;i++){
   var s=Seq(i);
   var st=s.TimeSteps[0];
   st.StepEnabled=true;
   st.StepDuration=new DimensionedParameter(Units.s,0.43703);
   st.DigitalData[1]=new DigitalDataPoint{ManualValue=true};
   st.DigitalData[1].DigitalPulse=new Pulse();
   st.AnalogGroup=new AnalogGroup("AO");
   var wf=new Waveform("hold");
   wf.YValues.Add(new DimensionedParameter(Units.V,1));
   st.AnalogGroup.addChannel(0,wf,true,false);
   // New objects, same settings. Change dictionary versions without changing output.
   mapping.Clear();
   mapping.Add(1,new HardwareChannel("Local1","Dev3","port0/line0",HardwareChannel.HardwareConstants.ChannelTypes.digital));
   for(int j=0;j<i;j++) st.DigitalData[1]=st.DigitalData[1];
   Func<SampleCache.Inputs> key=()=>SampleCache.Snapshot(s,10000000,w=>SampleCache.Channels(w,mapping,logical));
   c.Begin(key());
   if(c.Length("variable:Dev3",()=>{lengths++;return 1550;})!=1550)throw new Exception("length");
   for(int k=0;k<5;k++){
     Array result=c.Find<Array>(names[k]);
     if(i==0)c.Store(names[k],rows[k]);
     else if(!Object.ReferenceEquals(result,rows[k]))throw new Exception("repeat "+i+" missed "+names[k]);
   }
   var msg=c.Complete();Console.WriteLine(msg);
   if(!msg.Contains("4637248 bytes"))throw new Exception("bytes");
   if(i==5){
    wf.YValues[0].setBaseValue(2);
    c.Begin(key());Check(c.Find<Array>(names[0])==null,"analog change");
    c.Store(names[0],rows[0]);c.Complete();
    st.DigitalData[1].DigitalPulse.startDelayed=true;
    c.Begin(key());Check(c.Find<Array>(names[0])==null,"pulse edge");
    c.Store(names[0],rows[0]);c.Complete();
    logical[1].overridden=true;
    c.Begin(key());Check(c.Find<Array>(names[0])==null,"channel override");
   }
 }
 Check(lengths==1,"skip timebase sizing on five repeats");
 } 
 static void Run(){Repeat();
 var c=new SampleCache();var s=Seq(1);
 var ao=new double[1,4];var d=new byte[1,4];var clk=new byte[8];
 c.Begin(SampleCache.Snapshot(s,10000000));
 c.Store("ao",ao);c.Store("do",d);c.Store("clock",clk);
 Console.WriteLine(c.Complete());
 s=Seq(2);c.Begin(SampleCache.Snapshot(s,10000000));
 Check(c.Find<double[,]>("ao")==ao && c.Find<byte[,]>("do")==d && c.Find<byte[]>("clock")==clk,"unchanged AO DO clock, new sequence + ShotIndex");
 Console.WriteLine(c.Complete());
 c.Begin(SampleCache.Snapshot(s,5000000));
 Check(c.Find<double[,]>("ao")==null,"clock change");
 c.Store("ao",ao);c.Complete();
 s.TimeSteps[0].StepDuration=new DimensionedParameter(Units.s,0.01);
 c.Begin(SampleCache.Snapshot(s,5000000));Check(c.Find<double[,]>("ao")==null,"duration change");
 s.CommonWaveforms[0].EquationString="ShotIndex * t";
 c.Begin(SampleCache.Snapshot(s));c.Store("ao",ao);c.Complete();
 s.Variables.Find(v=>v.VariableName=="ShotIndex").VariableValue=3;
 c.Begin(SampleCache.Snapshot(s));Check(c.Find<double[,]>("ao")==null,"equation uses ShotIndex");
 c.Store("ao",ao);c.Begin(SampleCache.Snapshot(s));Check(c.Find<double[,]>("ao")==null,"interrupted build");
 c.Store("ao",ao);c.Complete();c.Reset();Check(c.Find<double[,]>("ao")==null,"disabled");
 s=Seq(1);
 var step=s.TimeSteps[0];
 step.StepEnabled=true;
 step.StepDuration=new DimensionedParameter(Units.s,0.001);
 step.DigitalData[1]=new DigitalDataPoint{DigitalContinue=false,ManualValue=true};
 var high=s.computeDigitalBuffer(1,1e-6);
 var clock=s.getVariableTimebaseClock(s.generateVariableTimebaseSegments(SequenceData.VariableTimebaseTypes.AnalogGroupControlledVariableFrequencyClock,1e-7));
 c.Begin(SampleCache.Snapshot(s)); c.Store("ttl",high);c.Store("clock",clock);c.Complete();
 c.Begin(SampleCache.Snapshot(s));Check(c.Find<bool[]>("ttl")==high && high[10] && c.Find<bool[]>("clock")==clock,"real digital and variable clock arrays");c.Complete();
 step.DigitalData[1].ManualValue=false;
 c.Begin(SampleCache.Snapshot(s));Check(c.Find<bool[]>("ttl")==null && !s.computeDigitalBuffer(1,1e-6)[10],"TTL changed");
 var shot=s.Variables.Find(v=>v.VariableName=="ShotIndex");
 step.StepDuration.parameter.variable=shot;
 c.Begin(SampleCache.Snapshot(s));c.Store("ttl",high);c.Complete();shot.VariableValue=2;
 c.Begin(SampleCache.Snapshot(s));Check(c.Find<bool[]>("ttl")==null,"direct variable changed");
 Check(TcpIpVisaResource.Normalize("TCPIP::127.0.0.1::5025::SOCKET").StartsWith("TCPIP0::"),"VISA socket");
 }
}



