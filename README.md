# Cicero-FastRepeat

A community modification of [Cicero Word Generator](https://github.com/akeshet/Cicero-Word-Generator) for repeated laboratory sequences. Includes the Windows Cicero client (x86) and Atticus server (x64) application source. The original author is Aviv Keshet. This project is independently maintained.

本项目基于实验室已有的 Cicero / Atticus 修改版，保留原有编辑界面和序列格式。主要目标是缩短固定参数重复实验的轮间等待时间。还包括通过 RS232 通道配置 TCP/IP VISA 仪器的支持。

## 选择版本

- **v4.0.0** 为已在一套 NI 系统上运行的 FastRepeat 基线。
- **v4.1.0-rc.1** 为分项计时预发布版，尚未完成实机验证。
- 具体变化和验证范围见 [CHANGELOG.md](CHANGELOG.md)。版本号只用于本分支，保留兼容性所需的原程序集标识。

## 构建与测试

本仓库是应用层源码覆盖版。**单独克隆无法完成构建**。保留兼容的原工程和本地授权依赖，详见 [BUILD.md](BUILD.md)。不要将实验配置、序列、日志或驱动提交到仓库。

## 使用

1. 在独立目录中保留可回退的客户端和服务器副本。两端使用同次构建的 CiceroRepeat.dll，分别保留对应架构的 DataStructures.dll。
2. 在 Atticus 的 Server Settings → Performance 中启用 ReuseNiSamples、ReuseNiTasks 和 FastRepeat。FastRepeat 默认关闭。
3. 在 Cicero 中连接单台服务器，选择 Run Iteration 0 或 Run Current Iteration，使用 Run Repeatedly。
4. 首轮发送完整序列。后续轮次对展开后的序列做快照比较，服务器核实上一轮完成状态及会话凭据。符合条件时跳过序列上传，NI 样本和任务另行判断是否可复用。Settings 和每轮日志仍然保留。
5. 纯 NI 可变时基输出满足保护条件时，客户端等待主时钟完成和输出计数确认。软件指令、采集和其他不支持的组合保留常规等待。不要跳过 Stop 或外部触发确认。

观察客户端的 sequence upload skipped 与 NI clock and output counts confirmed。服务器的 NI tasks REUSED 表示应用层没有重写输出缓冲区。Master Done callback to next Start call 是软件事件之间的时间，物理边沿间隔请用示波器测量。

## 运行边界

原系统使用 .NET Remoting 与 BinaryFormatter。只在隔离、可信的实验网络中运行，限制 TCP 5678 的访问来源。不要打开不可信序列、设置或运行日志。先用隔离负载验证首尾边沿、改参、延迟触发、异常中止及恢复。不要依赖软件替代硬件联锁。

## Attribution and license

Original Cicero program © 2008 Aviv Keshet. Upstream source and contributors are credited in [NOTICE.txt](NOTICE.txt). This modified application is distributed under [GPL-3.0-or-later](LICENSE), without warranty. Third-party components retain their own notices and licenses. No endorsement by the original authors is implied.

If you use Cicero in research, please cite Aviv Keshet and Wolfgang Ketterle, “A distributed, graphical user interface based, computer control system for atomic physics experiments”, *Review of Scientific Instruments* **84**, 015105 (2013), [doi:10.1063/1.4773536](https://doi.org/10.1063/1.4773536). Also identify the FastRepeat version or commit for reproducibility.
