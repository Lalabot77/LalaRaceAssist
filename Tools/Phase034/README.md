# CORE 034C — Offline Testing driving phase

Windows offline review · #904, #1047, #1070 · Racing DEV parent `45f21c8593c88928b2bfa54a5d31a7d067cba1ec`.

## Reproduce

On Windows with Visual Studio and Python 3, run `python -B Tools/Phase034/test.py`. It compiles the checkout's resolver, session predicates, nullable flag parser, frame and DriverAuthority with inert host and pit inputs. It cannot start SimHub or send commands. The original fails on the first completed out-lap with 100/0. This candidate passes 53 checks including pit precedence, leaving and returning to the car, stale or missing observation, driver swaps, playback, repeated visits, session replacement and the existing Practice, Warmup, Qualifying and Race codes. A synthetic Race with zero IDs exercises the AI classification, pending native AI testing.

For a trusted, extracted #1086 package run `node Tools/Phase034/home.cjs "path/to/Lala-Strategy 008B DEV.djson"`. It evaluates the Basic and Advanced Practice and Unavailable visibility formulas without any simulator action. Both the archive and the local 034B9 derivative passed 32 checks each.

## Evidence and limits

* VS 2022 MSBuild, Release / Any CPU, .NET Framework 4.8, C# 7.3, deployment disabled. Zero warnings or errors.
* Two private traces contained the same 400 to 0 transition with continuous eligible Offline Testing samples. Of 6,475 total frames, 4,879 fresh eligible driver samples were suitable for a resolver reconstruction. The parent reproduced every sampled phase. The correction changed 3,370 from 0 to 310 and preserved the rest. Garage and spectator flags were modelled from confirmed driving, pit phases from recorded state, and completed laps from lap progression. These are reconstructed inputs. The separate synthetic tests vary unavailable inputs directly.
* Lifecycle, observation, accounting, pit timing, measured fuel, guidance, command and dashboard contracts passed on this parent. The disposable combined check also included #1083, #1079 via #1085, #1080 via #1084, the relative attribution correction and 034B9 instrumentation. The combined dashboard audit required local expansion of 18 existing service registration expressions and the 020A extractor had to stop before the private diagnostic method. Neither adaptation changes a product file.
* No host, simulator or physical input test. After separate approval, verify Basic and Advanced across a completed out-lap, a second lap and another pit visit. Check leaving the car and reconnecting. Preserve read-only status for spectators and playback. Review Race separately.

The dashboard phase conveys presentation only. The change grants no command, persistence, learning or strategy rights. Leave the topic unmerged to retain the parent.
