# Only used in a private, temporary copy of the worker for offline tests.
function Get-FixtureHost {
    $fake=[pscustomobject]@{ Id=$HostId; SessionId=(Get-Process -Id $PID).SessionId; Path=$exe; StartTime=$fixtureStart; MainWindowHandle=[intptr]1
        HasExited=$false; Responding=$true; PrivateMemorySize64=0; WorkingSet64=0 }
    $fake|Add-Member ScriptMethod Refresh { $this.HasExited=[IO.File]::Exists("$Evidence/primary.close") -or [IO.File]::Exists("$Evidence/reserve.close") }
    $fake|Add-Member ScriptMethod CloseMainWindow {
        [IO.File]::WriteAllText("$Evidence/$Worker.close","normal")
    }
    $fake|Add-Member ScriptMethod WaitForExit {
        param($millis)
        $timer=[Diagnostics.Stopwatch]::StartNew()
        do { Start-Sleep -Milliseconds 25; $this.Refresh() } while (!$this.HasExited -and $timer.ElapsedMilliseconds -lt $millis)
    }
    $fake
}
