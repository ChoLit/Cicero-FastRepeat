using System;
using System.Reflection;
class CheckStartup {
 static int Main(){
 try {
 if(!Environment.Is64BitProcess)throw new Exception("Not x64");
 var asm=typeof(AtticusServer.ServerSettings).Assembly;
 foreach(var n in asm.GetReferencedAssemblies())if(n.Name!="NationalInstruments.DAQmx")Console.WriteLine(Assembly.Load(n).GetName().Name+" loaded");
 var problem=(string)asm.GetType("AtticusServer.AtticusServer").GetMethod("CheckDaqmx").Invoke(null,null);
 if(problem!=null){Console.WriteLine(problem);return 2;}
 var settings=new AtticusServer.ServerSettings();
 Console.WriteLine("PASS x64 ServerSettings constructor "+settings.ServerName);
 Console.WriteLine("Native DAQmx installed: "+System.IO.File.Exists(Environment.SystemDirectory+@"\nicaiu.dll"));
 return 0;
 } catch(Exception e){Console.WriteLine(e);return 1;}
 }
}

