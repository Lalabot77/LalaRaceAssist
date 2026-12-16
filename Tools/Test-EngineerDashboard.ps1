$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$root = Split-Path $PSScriptRoot
$path = Join-Path $root 'Dash Files\Lala-Race Engineer.simhubdash'
$zip = [IO.Compression.ZipFile]::OpenRead($path)
try {
    $pages = @{}
    foreach ($entry in $zip.Entries) {
        if ($entry.Name -notlike '*.djson') { continue }
        $reader = [IO.StreamReader]::new($entry.Open())
        try { $pages[$entry.Name] = $reader.ReadToEnd() | ConvertFrom-Json }
        finally { $reader.Dispose() }
    }
    $dash = $pages['Lala-Race Engineer.djson']
    $ids = @($dash.Screens.ScreenId)
    if ($ids.Count -lt 2 -or ($ids | Sort-Object -Unique).Count -ne $ids.Count) { throw 'Missing or duplicate screens' }
    $count = 0
    foreach ($screen in $dash.Screens) {
        if ($screen.Name -eq 'Overview') {
            foreach ($heading in @('RACING AHEAD','OUR CAR','RACING BEHIND','CLASS LEADER','FUEL & STINT','NEXT PIT STOP   /   LOCAL')) {
                $tile = @($screen.Items | Where-Object Text -eq $heading)
                if ($tile.Count -ne 1 -or $tile[0].Width -ne 440) { throw "Tile $heading" }
            }
            $cover = $screen.Items[-2]
            if ($cover.Width -ne 1200 -or $cover.Height -lt 89 -or $cover.BackgroundColor -notlike '#FF*') { throw 'Header mask' }
        }
        if ($screen.Name -in @('Pit','Adjust','Automatic pit')) {
            if (@($screen.Items | Where-Object TriggerAction -eq 'LalaLaunch.RE.ToggleServices').Count -ne 1) { throw 'Service toggle' }
        }
        if ($screen.Name -eq 'Automatic pit') {
            $back = $screen.Items[0]
            $dismiss = @($screen.Items | Where-Object { $_.TriggerAction -eq 'LalaLaunch.RE.DismissPit' })
            if ($back.Width -ne 1200 -or $back.Height -ne 800 -or $back.BackgroundColor -notlike '#FF*' -or
                $dismiss.Count -ne 1 -or $dismiss[0].Top -lt 665) { throw 'Automatic pit masking or dismissal' }
        }
        if ($screen.Name -notin @('Class','H2H')) {
            $markers = @($screen.Items | Where-Object Name -like '*Marker')
            if ($markers.Count -ne 10) { throw "Missing traffic markers on $($screen.Name)" }
            foreach ($marker in $markers) {
                if ($marker.Bindings.Top.Formula.Expression -notmatch 'GapSec' -or
                    $marker.Bindings.Visible.Formula.Expression -notmatch 'WideTraffic' -or
                    $marker.Bindings.Visible.Formula.Expression -notmatch '<=') { throw "Unbounded marker" }
            }
        }
        if ($screen.Name -eq 'Class' -and @($screen.Items | Where-Object Name -like 'Board*.*').Count -ne 64) {
            throw 'Eight class rows with eight cells required'
        }
        if ($screen.Name -notin @('Overview','Automatic pit')) {
            $backButton = @($screen.Items | Where-Object { $_.Behavior.Settings.ScreenId -eq $dash.Screens[0].ScreenId })
            $mask = @($screen.Items | Where-Object TriggerAction -eq 'LalaLaunch.RE.Acknowledge')
            if ($backButton.Count -ne 1 -or $backButton[0].Left -ne 905 -or $mask.Count -ne 1 -or
                $mask[0].Width -gt $backButton[0].Left) { throw "Return covered on $($screen.Name)" }
        }
        foreach ($item in $screen.Items) {
            if ($item.Left -ge 922 -and $item.Top -gt 6 -and $item.Top -lt 96) { throw "Traffic under header on $($screen.Name)" }
            if ($item.Left -lt 0 -or $item.Top -lt 0 -or ($item.Left + $item.Width) -gt $dash.BaseWidth -or
                ($item.Top + $item.Height) -gt $dash.BaseHeight) { throw "Outside $($screen.Name)" }
            if ($item.Behavior -and $ids -notcontains $item.Behavior.Settings.ScreenId) { throw 'Unknown screen' }
            if ($item.TriggerAction -and $item.TriggerAction -notmatch '^LalaLaunch\.RE\.') { throw 'External action' }
            if ($item.FileName -and !$pages.ContainsKey($item.FileName)) { throw 'Widget missing' }
            $count++
        }
    }
    foreach ($page in $pages.Values) {
        foreach ($item in $page.Screens.Items) {
            if ($item.SimulateKey) { throw 'Unexpected key binding' }
            if ($item.FileName -and !$pages.ContainsKey($item.FileName)) { throw "Widget missing $($item.FileName)" }
        }
    }
    # The numeric export retains its zero sentinel. The dashboard must check the validity flag.
    $strategy = [IO.Compression.ZipFile]::OpenRead((Join-Path $root 'Dash Files\Lala-Strategy Dash.simhubdash'))
    try {
        $reader = [IO.StreamReader]::new($strategy.GetEntry('Lala-Strategy Dash/Lala-Strategy Dash.djson').Open())
        try { $content = $reader.ReadToEnd() }
        finally { $reader.Dispose() }
        if (!$content.Contains("isnull([LalaLaunch.Fuel.ObserverUnavailable],false) or not isnull([LalaLaunch.Fuel.Burn.TargetValid],false),'--',format([LalaLaunch.Fuel.Burn.Target]")) {
            throw 'Strategy target must respect observer and input validity'
        }
    }
    finally { $strategy.Dispose() }
    "PASS $($ids.Count) Engineer screens, $count items and $($pages.Count - 1) widgets"
}
finally { $zip.Dispose() }
