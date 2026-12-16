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
        foreach ($item in $screen.Items) {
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
    "PASS $($ids.Count) Engineer screens, $count items and $($pages.Count - 1) widgets"
}
finally { $zip.Dispose() }
