## v4.1.0-rc.1 — 2026-12-26

- Instrumented AtticusServer/ServerRuntime/AtticusServerCommunicator.cs and updated the server mock. The original stop order and trigger checks remain in place.
- Repeat detail ms reports individual Stop durations, software clock cleanup and collection. Values after cumulative from Done share one origin and must not be added together.
- Diagnostics are pending hardware verification. Keep the V4 client and shared DLL for this server-only change.

## v4.0.0 — 2026-12-26

Initial source import of the lab-modified application, based on Aviv Keshet's Cicero Word Generator. The exact upstream base commit and earlier local edit dates are unknown. This is the date of the FastRepeat source release.

- Cicero and Atticus add TCP/IP VISA resources, NI sample caching, conditional task reuse and an optional repeat endpoint. Local UI fixes are preserved.
- Fixed repeats compare ordered expanded steps, preserve settings transfer and handle run-log filename collisions.
- Tested sample invalidation, loopback VISA and x86/x64 simulated repeat communication. NI hardware was exercised on one installation. Results depend on the sequence and hardware.
- The build script now accepts external paths. This source release omits local binaries, generated interop wrappers, compiled resources, user settings and experimental files.
