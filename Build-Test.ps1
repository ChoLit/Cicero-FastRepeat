param([Parameter(Mandatory)][string]$WordGeneratorRoot,[string]$FrontPanelRoot,[switch]$SkipDriverProbe)
$ErrorActionPreference='Stop'
$w=$PSScriptRoot
$root=(Resolve-Path -LiteralPath $WordGeneratorRoot).Path
$a="$root\AtticusServer"
$ms='C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe'
$csc=Join-Path (Split-Path $ms) 'Roslyn\csc.exe'
# Keep the exact local serialization types. Only convert the two known unsigned IL-only copies to AnyCPU.
$managed="$w\obj\AtticusAnyCPU"
New-Item -Type Directory -Force $managed | Out-Null
foreach($name in 'DataStructures.dll','dotMath.dll'){
 $path="$a\bin\Debug\$name"
 $bytes=[IO.File]::ReadAllBytes($path)
 $pe=[BitConverter]::ToInt32($bytes,60)
 $opt=$pe+24
 $rva=[BitConverter]::ToInt32($bytes,$opt+208)
 $section=$opt+[BitConverter]::ToUInt16($bytes,$pe+20)
 $delta=$rva-[BitConverter]::ToInt32($bytes,$section+12)
 if($delta -lt 0 -or $delta -ge [BitConverter]::ToInt32($bytes,$section+16)){throw "Unknown CLR header: $name"}
 $flags=[BitConverter]::ToInt32($bytes,$section+20)+$delta+16
 if([BitConverter]::ToUInt32($bytes,$flags) -ne 3 -or [Reflection.AssemblyName]::GetAssemblyName($path).GetPublicKey().Length){throw "Expected unsigned x86 IL only: $name"}
 $bytes[$flags]=1
 [IO.File]::WriteAllBytes("$managed\$name",$bytes)
}
& $csc /nologo /target:library /platform:anycpu "/r:$managed\DataStructures.dll" "/out:$managed\CiceroRepeat.dll" "$w\RepeatLink.cs"
if($LASTEXITCODE){throw "Repeat link build failed"}
foreach($server in $false,$true){
$d=if($server){"$w\AtticusServer"}else{$w}
$o=if($server){$a}else{$root}
$n=if($server){'AtticusServer'}else{'WordGenerator'}
$platform=if($server){"x64"}else{"x86"}
$out="$d\bin\RepeatTest"
if($server){$out="$d\bin\RepeatTest64"}
New-Item -ItemType Directory -Force $out | Out-Null
$proj=[xml](Get-Content (Get-ChildItem "$d\*.csproj").FullName -Raw)
$files=$proj.Project.ItemGroup.Compile.Include|Where-Object {$_}|ForEach-Object {if($server -and $_ -like "Wrappers\*"){"$a\$_"}else{"$d\$_"}}
$refs=$proj.Project.ItemGroup.Reference.Include|Where-Object {$_}| ForEach-Object {$nm=$_.Split(',')[0]+'.dll';if($nm.StartsWith('System')){"/r:$nm"}elseif($server){"/r:$a\bin\Debug\$nm"}else{"/r:$root\lib\$nm"}}
if($server){$refs+="/r:$managed\DataStructures.dll"}
$res=Get-ChildItem "$o\obj\Debug\*.resources"|ForEach-Object {"/resource:$($_.FullName),$($_.Name)"}
Copy-Item "$managed\CiceroRepeat.dll" $out -Force
& $csc /nologo "/r:$managed\CiceroRepeat.dll" /target:winexe "/platform:$platform" /warn:0 /optimize+ "/out:$out\$n.exe" $refs $res $files | Select-Object -First 9
if($LASTEXITCODE){throw "Build failed: $n"}
}
$t="$w\tests";$csc=Join-Path (Split-Path $ms) 'Roslyn\csc.exe'; Copy-Item "$managed\DataStructures.dll","$managed\dotMath.dll","$a\bin\Debug\MySql.Data.dll" $t -Force; & $csc /nologo /platform:x64 "/out:$t\Check.exe" "/r:$t\DataStructures.dll" "$w\AtticusServer\ServerRuntime\SampleCache.cs" "$w\TcpIpVisaResource.cs" "$t\Check.cs"; if($LASTEXITCODE){throw "Compile failed"}; & "$t\Check.exe"; if($LASTEXITCODE){throw "Cache test failed"}
$t="$w\tests";$csc=Join-Path (Split-Path $ms) 'Roslyn\csc.exe';Copy-Item "$a\bin\Debug\NationalInstruments.VisaNS.dll","$a\bin\Debug\NationalInstruments.Common.dll" $t -Force; & $csc /nologo /platform:x64 "/out:$t\Loopback.exe" "/r:$t\DataStructures.dll" "/r:$t\NationalInstruments.Common.dll" "/r:$t\NationalInstruments.VisaNS.dll" "$w\AtticusServer\ServerRuntime\VisaSessions.cs" "$t\Loopback.cs";if($LASTEXITCODE){throw "Compile failed"}; & "$t\Loopback.exe"; if($LASTEXITCODE){throw "VISA test failed"}
$client="$w\bin\RepeatTest";$serverDir="$w\AtticusServer\bin\RepeatTest64";
Copy-Item "$root\lib\*.dll","$root\bin\Debug\WordGenerator.exe.config" $client -Force
Copy-Item "$a\bin\Debug\AtticusServer.exe.config" $serverDir -Force
Get-ChildItem "$a\bin\Debug\*.dll"|Where-Object {$_.Name -notin 'libFrontPanel-pinv.dll','DataStructures.dll','dotMath.dll','okFrontPanel.dll'}|Copy-Item -Destination $serverDir -Force


$x64=$FrontPanelRoot
Copy-Item "$managed\*.dll" $serverDir -Force
if($x64){Copy-Item "$x64\libFrontPanel-pinv.dll","$x64\okFrontPanel.dll","$a\bin\Debug\AvivFPGA2.bit" $serverDir -Force}
& $csc /nologo /platform:x64 "/out:$serverDir\CheckStartup.exe" "/r:$serverDir\AtticusServer.exe" "/r:$serverDir\DataStructures.dll" "$w\tests\CheckStartup.cs"
if($LASTEXITCODE){throw 'Compile probe failed'}
Copy-Item "$serverDir\AtticusServer.exe.config" "$serverDir\CheckStartup.exe.config" -Force
& "$w\tests\TestRepeat.ps1"
if($SkipDriverProbe){return}
& "$serverDir\CheckStartup.exe"
if($LASTEXITCODE){throw 'Startup check failed'}



