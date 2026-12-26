# Windows 构建说明

使用 PowerShell 7、VS 2022 Build Tools 的 Roslyn 和 .NET Framework 开发环境。脚本默认查找标准 BuildTools 安装路径。两个 csproj 提供源文件和引用清单，请用脚本编译。

## 外部输入

- WordGeneratorRoot 指向与本地修改版兼容的原工程。上游入口为 https://github.com/akeshet/Cicero-Word-Generator 。原版 master 与本地版本可能存在类型差异。
- 客户端需要 lib 中的 DataStructures.dll、dotMath.dll、MySql.Data.dll 及 bin/Debug/WordGenerator.exe.config。
- 服务器需要 AtticusServer/Wrappers 中的 NiSync.cs、niRFSG.cs 和 AtticusServer/bin/Debug 下的原依赖与配置，包括 DAQmx、Common、NI4882、VisaNS 和 FrontPanel 的托管引用。保留本地使用的 DataStructures 和 dotMath 版本。脚本仅为已知布局的未签名 IL 副本调整架构标记。
- 两个原项目的 obj/Debug 目录须已有匹配的 .resources。缺少时先在原工程中生成资源。界面资源变更后须重新生成。
- 安装匹配的 NI-VISA 和 NI-DAQmx 驱动。原测试环境引用 DAQmx 20.1.40.49152。可用 FrontPanelRoot 指定包含两个 x64 FrontPanel DLL 的文件夹，此时另需原服务器 bin/Debug/AvivFPGA2.bit。

~~~powershell
.\Build-Test.ps1 -WordGeneratorRoot 'C:\local\WordGenerator' -SkipDriverProbe
~~~

脚本在本仓库 bin/RepeatTest 和 AtticusServer/bin/RepeatTest64 生成测试版本。请勿在运行中的目录编译。SkipDriverProbe 只跳过最后的驱动探测，不会跳过 VISA 回环或模拟握手。测试需要本机 TCP 回环。模拟测试没有连接 NI 板卡。

硬件验证需在测试副本中进行，使用适配当前安装的配置、驱动和 x64 原生库。客户端和服务器的程序集不可混用。请勿将厂商库和本地生成物再次发布。
