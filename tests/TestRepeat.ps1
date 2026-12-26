$ErrorActionPreference="Stop"
$w=Split-Path $PSScriptRoot
$cc='C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
$p="$PSScriptRoot\repeat"
$s=Get-Content "$w\AtticusServer\ServerRuntime\AtticusServerCommunicator.cs" -Raw
$start=$s.IndexOf('private sealed class RepeatService')
$end=$s.IndexOf("}",$s.IndexOf("return true;",$s.IndexOf("private bool PureNiRepeat")))+1
foreach($arch in 'x64','x86'){
 $o="$p\$arch"
 New-Item -ItemType Directory -Force $o|Out-Null
 if($arch -eq 'x64'){
 $bin="$w\AtticusServer\bin\RepeatTest64"
 (Get-Content "$PSScriptRoot\Mock.cs.in" -Raw).Replace('// INSERT',$s.Substring($start,$end-$start))|Set-Content "$o\Mock.cs"
 $src=@("$o\Mock.cs")
 }else{$bin="$w\bin\RepeatTest";$src=@("$w\FastRepeatSession.cs","$PSScriptRoot\RepeatClient.cs")}
 foreach($lib in 'CiceroRepeat','DataStructures','dotMath','MySql.Data'){Copy-Item "$bin\$lib.dll" $o -Force}
 & $cc /nologo /warn:0 "/platform:$arch" "/out:$o\test.exe" "/r:$o\DataStructures.dll" "/r:$o\CiceroRepeat.dll" /r:System.Runtime.Remoting.dll $src
 if($LASTEXITCODE){throw 'compile'}
}
$port="$p\$([guid]::NewGuid()).txt"
$proc=Start-Process "$p\x64\test.exe" -ArgumentList ('"'+$port+'"') -PassThru -WindowStyle Hidden
try{
 for($i=0;$i -lt 60 -and !(Test-Path $port) -and !$proc.HasExited;$i++){Start-Sleep -Milliseconds 100}
 if(Test-Path "$port.err"){throw (Get-Content "$port.err" -Raw)}
 & "$p\x86\test.exe" (Get-Content $port -Raw) "$p\log"
 if($LASTEXITCODE){throw 'client'}
}finally{Set-Content "$port.stop" "end"; $proc.WaitForExit(1500)}
