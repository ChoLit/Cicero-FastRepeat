using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using AtticusServer;
using DataStructures;
class Loopback {
 static int Main(){
 var listener=new TcpListener(IPAddress.Loopback,0);
 var visa=new VisaSessions();
 try{
 listener.Start();
 var hc=new HardwareChannel("Local1","TCPIP","TCPIP0::127.0.0.1::"+((IPEndPoint)listener.LocalEndpoint).Port+"::SOCKET",HardwareChannel.HardwareConstants.ChannelTypes.rs232);
 visa.GetWriter(hc,false)("FREQ 100");
 using(var peer=listener.AcceptTcpClient()){
 peer.ReceiveTimeout=3000;
 using(var reader=new StreamReader(peer.GetStream())){
 if(reader.ReadLine()!="FREQ 100")throw new Exception("Immediate write");
 for(int i=0;i<2;i++){
 visa.GetWriter(hc,true)("FREQ 200");
 if(reader.ReadLine()!="FREQ 200")throw new Exception("Shot "+i);
 }
 Console.WriteLine("PASS VISA localhost: immediate + two identical writes on one session");
 }}
 return 0;
 }catch(Exception e){Console.WriteLine(e);return 1;}
 finally{visa.Clear();listener.Stop();}
 }
}
