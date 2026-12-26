using System;
using System.IO;
using DataStructures;
using WordGenerator;
using CiceroRepeat;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
class Client {
 static void Main(string[] args){try{
 ChannelServices.RegisterChannel(new TcpClientChannel(),false);
 var service=(RepeatLink)Activator.GetObject(typeof(RepeatLink),args[0]);
 if(!service.Enabled())throw new Exception("disabled");
 var sess=new FastRepeatSession();
 var s=new SequenceData();
 var group=new TimestepGroup("loop"){LoopTimestepGroup=true,LoopCount=new DimensionedParameter(Units.s,8)};
 s.TimestepGroups.Add(group);
 var step=new TimeStep("pulse"){MyTimestepGroup=group,StepEnabled=true,StepDuration=new DimensionedParameter(Units.s,0.001)};
 s.TimeSteps.Add(step);
 s.Variables.Add(new Variable{VariableName="v",VariableValue=1});
 step.DigitalData[1]=new DigitalDataPoint{ManualValue=true};
 step.AnalogGroup=new AnalogGroup("AO");
 var wf=new Waveform("hold");
 wf.YValues.Add(new DimensionedParameter(Units.V,1));
 step.AnalogGroup.addChannel(0,wf,true,false);
 Action<bool> send=skip=>{
 s.createLoopCopies();
 Console.WriteLine("Steps "+s.TimeSteps.Count);
 if(s.TimeSteps.Count<2)throw new Exception("loop");
 if(!sess.SelectCore(service,new DateTime(12345),0,s,msg=>{Console.WriteLine(msg);if(skip!=msg.Contains("skipped"))throw new Exception("upload");}))throw new Exception("select");
 s.cleanupLoopCopies();};
 send(false);send(true);s.Variables[0].VariableValue=2;send(false);send(true);
 step.DigitalData[1].ManualValue=false;send(false);wf.YValues[0]=new DimensionedParameter(Units.V,2);send(false);
 step.StepDuration=new DimensionedParameter(Units.s,0.002);send(false);send(true);
 var settings=new SettingsData{SavePath=Path.GetFullPath(args[1]),UseParisStyleFileTimestamps=false};
 var log=new RunLog(DateTime.Now,DateTime.Now,s,settings,"test.seq","test.set");
 if(!File.Exists(log.WriteLogFile())||log.WriteLogFile()!=null||!File.Exists(FastRepeatSession.SaveCollision(log)))throw new Exception("logs");
 Console.WriteLine("PASS x86/x64 + logs");
 }catch(Exception e){Console.WriteLine(e);Environment.Exit(1);}}
}
