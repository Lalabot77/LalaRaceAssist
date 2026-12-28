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
    function Get-DashboardItems($items) {
        foreach ($node in $items) {
            $node
            if ($node.Childrens) { Get-DashboardItems $node.Childrens }
        }
    }
    $chrome=@($dash.Screens | Where-Object IsForegroundLayer)
    if ($chrome.Count -ne 1 -or $ids.Count -ne 18) { throw 'Missing linked detail navigation or original screen' }
    $routes = @{}
    foreach ($view in $dash.Screens) { $routes[$view.Name] = $view.ScreenId }
    $map = $pages['EngineerCircuit.djson']
    $clock = $pages['EngineerClock.djson']
    if ($map.Screens.Count -ne 2 -or $clock.Screens.Count -ne 1) { throw 'Missing shared clock or circuit mode' }
    foreach ($index in 0,1) {
        $mode = $map.Screens[$index]
        $kind = @('GeneratedStaticMapItem','GeneratedMapItem')[$index]
        $taps = @($mode.Items | Where-Object { $_.Behavior.'$type' -like '*.NextScreenBehavior,*' })
        $native = @($mode.Items | Where-Object { $_.'$type' -like "*.$kind,*" })
        if ($native.Count -ne 1 -or $native.Bindings.Visible.Formula.Expression -notmatch 'RE.Valid' -or
            ($index -eq 1 -and $native.Bindings.Visible.Formula.Expression -notmatch 'RE.Driving') -or
            $taps.Count -ne 1 -or $taps[0].TriggerAction -or $taps[0].Width -lt 880 -or $taps[0].Height -lt 550) {
            throw "Unsafe or missing circuit mode $kind"
        }
    }
    # 003D keeps automatic driver assistance independent of the selectable class projection.
    $alerts = [IO.Compression.ZipFile]::OpenRead((Join-Path $root 'Dash Files\Lala-Alerts Overlay.simhubdash'))
    try {
        function Get-RejoinHash($archive, $folder) {
            $stream = ($archive.Entries | Where-Object { $_.FullName.Replace('\','/') -eq "$folder/DashRejoinWidget.djson" }).Open()
            try { (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash }
            finally { $stream.Dispose() }
        }
        $expected = '529d9f87a117c9964f836c3629cb542db1dc0be23d04e538ca4bbae24dcc34cb'
        if ((Get-RejoinHash $alerts 'Lala-Alerts Overlay') -ne $expected -or
            (Get-RejoinHash $zip 'Lala-Race Engineer') -ne $expected) { throw 'Rejoin artwork changed' }
        $reader = [IO.StreamReader]::new(($alerts.Entries | Where-Object Name -eq 'LalaAlerts.djson').Open())
        try { $parent = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
        $gate = (Get-DashboardItems $parent.Screens.Items | Where-Object Name -eq RejoinAssist).Bindings.Visible.Formula.Expression
        $hostNodes = $pages['EngineerAssist.djson'].Screens.Items
        if (!$gate -or $gate -notmatch 'changed\(20000, \[LalaLaunch.MsgCxPressed\]\)' -or
            $hostNodes[0].FileName -ne 'DashRejoinWidget.djson' -or
            @($hostNodes | Where-Object { !$_.Visible -or $_.Bindings.Visible }).Count -or
            $hostNodes[1].TriggerAction) { throw 'Rejoin gate or cancellation mismatch' }
    } finally { $alerts.Dispose() }
    $activation = @($dash.Variables.DashboardVariables | Where-Object VariableName -eq RERejoinActive)
    if ($activation.Count -ne 1 -or !$activation[0].EvaluateBeforeScreenRoles -or
        $activation[0].ValueExpression.Expression -cne "($gate) and isnull([LalaLaunch.RE.Driving],false)") {
        throw 'One shared cancellation window must gate every touch surface'
    }
    $hosts = @($dash.Screens | Where-Object Name -in 'Overview','Detail navigation','Automatic pit')
    if ($hosts.Count -ne 3) { throw 'Assist host coverage' }
    foreach ($view in $hosts) {
        $hostItem = @($view.Items | Where-Object FileName -eq 'EngineerAssist.djson')
        if ($hostItem.Count -ne 1 -or $hostItem[0].Bindings.Visible.Formula.Expression -cne 'isnull([variable.RERejoinActive],false)') {
            throw "Driver assist host on $($view.Name)"
        }
    }
    $gallery = @(Get-DashboardItems ($dash.Screens | Where-Object Name -eq Traffic).Items)
    $previews = @($gallery | Where-Object Name -like 'Choice.*.Preview' | Sort-Object Left)
    if (($previews.FileName -join ',') -ne 'EngineerTraffic.djson,EngineerTrend.djson,EngineerPitExit.djson,EngineerClassProgress.djson' -or
        ($gallery | Where-Object TriggerAction -eq LalaLaunch.RE.TrafficScale)) { throw 'Gallery contents or scale ownership' }
    $fuel = @(Get-DashboardItems ($dash.Screens | Where-Object Name -eq Fuel).Items)
    if (@($fuel | Where-Object { $_.TriggerAction -eq 'LalaLaunch.RE.OpenFuel' -and $_.Behavior.Settings.ScreenId -eq $routes['Confirm'] }).Count -ne 4) { throw 'Fuel entry routes' }
    $controls = @(Get-DashboardItems ($dash.Screens | Where-Object Name -eq Adjust).Items)
    $actions = @{Less='AddDown'; More='AddUp'; Zero='Zero'; Max='Max'}
    foreach ($key in $actions.Keys) {
        $item = @($controls | Where-Object Name -eq "Adjust.$key.Tap")
        $gate = $item[0].Bindings.IsEnabled.Formula.Expression
        if ($item.Count -ne 1 -or $item[0].TriggerAction -ne "LalaLaunch.RE.$($actions[$key])" -or
            $gate -notmatch 'RE.PitReady' -or ($key -eq 'Less' -and $gate -notmatch 'RE.CanSubtract') -or
            ($key -eq 'More' -and $gate -notmatch 'RE.CanAdd')) { throw "Unsafe fuel action $key" }
    }
    foreach ($page in $pages.Values) {
        foreach ($svg in (Get-DashboardItems $page.Screens.Items | Where-Object SVGFile)) {
            if (!$zip.GetEntry("Lala-Race Engineer/svg/$($svg.SVGFile)")) { throw "Missing icon $($svg.SVGFile)" }
        }
    }
    $clockIds = @()
    $traffic=$pages['EngineerTraffic.djson']
    if ($traffic.BaseWidth -ne 290 -or $traffic.BaseHeight -ne 693) { throw 'Incorrect traffic size' }
    $picker = @($dash.Variables.DashboardVariables | Where-Object VariableName -eq 'REPanel')
    if ($picker.Count -ne 1 -or $picker.ValueExpression.Expression -notmatch 'RE.WideTraffic') {throw 'Selection owner'}
    $trafficNodes = @(Get-DashboardItems $traffic.Screens.Items)
    $stop = @(Get-DashboardItems $pages['EngineerStop.djson'].Screens.Items)
    foreach ($action in 'ToggleServices','ZeroMax','Tyres') {
        if (@($stop | Where-Object TriggerAction -eq "LalaLaunch.RE.$action").Count -ne 1) {throw "Stop $action"}
    }
    $order = @($stop | Where-Object Name -in 'Exit.Behind','Exit.Team','Exit.Ahead' | Sort-Object Left)
    if (($order.Name -join ',') -ne 'Exit.Behind,Exit.Team,Exit.Ahead') {throw 'Pit exit sequence'}
    foreach ($name in 'EngineerAhead','EngineerBehind','EngineerDuel','EngineerOrder') {
        $views = $pages["$name.djson"].Screens
        $required = if ($name -eq 'EngineerDuel') {3} else {2}
        if ($views.Count -ne $required) {throw "Missing views $name"}
        foreach ($view in $views) {
            $links = @(Get-DashboardItems $view.Items | Where-Object { $_.Behavior.Settings.ScreenId })
            if (($links.Behavior.Settings.ScreenId | Sort-Object -Unique).Count -ne $required -or
                @($links | Where-Object { $_.Behavior.Settings.ScreenId -notin $views.ScreenId }).Count) {throw "Selector $name"}
        }
    }
    if (@($trafficNodes | Where-Object Name -like 'Bar*.Anchor').Count -ne 10 -or
        @($trafficNodes | Where-Object Name -eq 'Traffic.Priority').Count -ne 1) {throw 'Traffic priority'}
    $bars=@(Get-DashboardItems $traffic.Screens.Items | Where-Object Name -like 'Traffic.Draw*')
    if ($bars.Count -ne 10) { throw 'Missing physical traffic bars' }
    foreach ($bar in $bars) {
        $top=$bar.Bindings.Top.Formula.Expression
        $gate=$bar.Bindings.Visible.Formula.Expression
        if ($top -notmatch 'Bar\d+\.Gap' -or $top -notmatch '270.0' -or $gate -notmatch 'variable.REPanel' -or
            $gate -notmatch '<=' -or $top -match 'Threat') { throw 'Unbounded or displaced traffic' }
    }
    $count = 0
    $trafficIds = @()
    foreach ($screen in $dash.Screens) {
        $nodes = @(Get-DashboardItems $screen.Items)
        $auto = $screen.Name -eq 'Automatic pit'
        $overviewPage = $screen.Name -eq 'Overview'
        if ($screen.Name -in @('Race Plan','Stint','Weather','Track Map','Fuel','Traffic','Automatic pit')) {
            $instance = @($nodes | Where-Object FileName -eq 'EngineerClock.djson')
            if ($instance.Count -ne 1) { throw "Clock on $($screen.Name)" }
            $clockIds += $instance[0].WidgetUniqueInstanceId
        }
        if ($overviewPage) {
            $targets = @{Race='Race Plan'; Stint='Stint'; Temps='Weather'; Conditions='Track Map'}
            foreach ($cell in $targets.Keys) {
                $tap = @($nodes | Where-Object Name -eq "Header.$cell.Tap")
                if ($tap.Count -ne 1 -or $tap[0].Behavior.Settings.ScreenId -ne $routes[$targets[$cell]]) {
                    throw "Header route $cell"
                }
            }
            foreach ($name in 'Ahead','Behind','Team','Leader','Fuel','Pit') {
                $tile = @($nodes | Where-Object Name -eq $name)
                if ($tile.Count -ne 1 -or $tile[0].Width -ne 440 -or $tile[0].Height -ne 225) { throw "Tile $name" }
            }
            $fit = @($nodes | Where-Object { $_.Name -like '*.Identity' -or $_.Name -eq 'Team.Driver' })
            if ($fit.Count -ne 4) { throw 'Missing name fields' }
            foreach ($text in $fit) {
                $formula=$text.Bindings.FontSize.Formula
                $key=if ($text.Name -eq 'Team.Driver') {'Driver'} else {$text.Name}
                if ($formula.Interpreter -ne 1 -or !$formula.Expression.Contains("LalaLaunch.RE.Overview.$key'") -or
                    !$formula.Expression.Contains("Math.min($($text.FontSize), Math.floor($($text.Width - 8) / Math.max(1,s.length)))")) {
                    throw 'Unbounded driver label or incorrect subject'
                }
            }
            if (@($nodes | Where-Object { $_.Behavior.Settings.ScreenId }).Count -ne 11) { throw 'Overview destinations' }
        }
        if ($screen.Name -in @('Pit','Automatic pit')) {
            if (@($nodes | Where-Object FileName -eq 'EngineerStop.djson').Count -ne 1) {throw 'Shared services'}
        }
        if ($screen.Name -eq 'Confirm') {
            if (@($nodes | Where-Object TriggerAction -eq 'LalaLaunch.RE.CloseFuel').Count -ne 2) {throw 'Close fuel controls'}
        }
        if ($screen.Name -eq 'Traffic') {
            $choices = @($nodes | Where-Object TriggerSimHubInputName -like 'LalaRE003View*')
            if (($choices.TriggerSimHubInputName | Sort-Object -Unique).Count -ne 4 -or
                @($choices | Where-Object { $_.Behavior.Settings.ScreenId -ne $ids[0] -or $_.Height -lt 690 }).Count) {throw 'Gallery routes'}
        }
        if ($screen.Name -eq 'Adjust') {
            if (@($nodes | Where-Object TriggerAction -eq 'LalaLaunch.RE.ToggleServices').Count -ne 1) { throw 'Service toggle' }
        }
        if ($auto) {
            $back = $nodes | Where-Object Name -eq 'Automaticpit.Surface.Caption'
            $dismiss = @($nodes | Where-Object TriggerAction -eq 'LalaLaunch.RE.DismissPit')
            if ($back.Width -ne 1200 -or $back.Height -ne 800 -or $back.BackgroundColor -notlike '#FF*' -or
                $dismiss.Count -ne 1 -or $dismiss[0].Top -gt 10 -or $dismiss[0].Left -ne 905 -or !$screen.IsOverlayLayer) { throw 'Automatic pit masking or dismissal' }
        }
        if ($overviewPage -or $auto -or $screen.IsForegroundLayer) {
            $width = if ($screen.IsForegroundLayer -or $auto) {903} else {1200}
            $cover = @($nodes | Where-Object Name -eq 'Message.Banner')
            $mask = @($nodes | Where-Object TriggerAction -eq 'LalaLaunch.RE.Acknowledge')
            if ($cover.Count -ne 1 -or $cover[0].Width -ne $width -or $cover[0].Height -lt 94 -or
                $cover[0].BackgroundColor -notlike '#FF*' -or $mask.Count -ne 1 -or $mask[0].Width -ne $width -or
                $screen.Items[-1].Bindings.Visible.Formula.Expression -notmatch 'RE.Message') { throw 'Header mask' }
        } else {
            $target = if ($screen.Name -eq 'Adjust') {$routes['Pit']} else {$ids[0]}
            $backButton = @($nodes | Where-Object { $_.Behavior.Settings.ScreenId -eq $target -and $_.Left -eq 905 -and $_.Top -lt 94 })
            if ($backButton.Count -ne 1 -or $backButton[0].Left -ne 905 -or $screen.ForegroundLayerScreenId -ne $chrome[0].ScreenId -or
                ($screen.Name -eq 'Confirm' -and $backButton[0].TriggerAction -ne 'LalaLaunch.RE.CloseFuel')) { throw "Return on $($screen.Name)" }
        }
        if ($auto) {
            if (@($nodes | Where-Object Name -eq 'Visit.PitExit').Count -ne 1 -or
                @($nodes | Where-Object Name -eq 'Merge.ExitMarker').Count -ne 1 -or
                @($nodes | Where-Object { $_.Behavior -or $_.Name -eq 'Traffic.Gallery.Tap' }).Count) {throw 'Automatic merge view'}
        }
        elseif (!$screen.IsForegroundLayer -and $screen.Name -notin @('Class','H2H','Traffic')) {
            $widget=@($nodes | Where-Object FileName -eq 'EngineerTraffic.djson')
            if ($widget.Count -ne 1 -or $widget[0].Top -lt 96 -or $widget[0].Left -ne 905) {throw "Traffic panel on $($screen.Name)"}
            $trafficIds+=$widget[0].WidgetUniqueInstanceId
        }
        if ($screen.Name -eq 'Class' -and @(Get-DashboardItems $pages['EngineerOrder.djson'].Screens[0].Items | Where-Object Name -like 'Board*.Rank').Count -ne 8) { throw 'Class rows' }
        foreach ($item in $nodes) {
            $count++
            if ($null -ne $item.Left -and ($item.Left -lt 0 -or $item.Top -lt 0 -or ($item.Left + $item.Width) -gt $dash.BaseWidth -or
                ($item.Top + $item.Height) -gt $dash.BaseHeight)) { throw "Outside $($screen.Name)" }
            if ($item.Behavior -and $ids -notcontains $item.Behavior.Settings.ScreenId) { throw 'Unknown screen' }
        }
    }
    if (($trafficIds | Sort-Object -Unique).Count -ne 13 -or ($clockIds | Sort-Object -Unique).Count -ne 7) { throw 'Widget instances' }
    foreach ($page in $pages.Values) {
        foreach ($item in (Get-DashboardItems $page.Screens.Items)) {
            if ($item.SimulateKey) { throw 'Unexpected key binding' }
            if ($item.FileName -and !$pages.ContainsKey($item.FileName)) { throw "Widget missing $($item.FileName)" }
            if ($page -eq $traffic -or $page -eq $dash -or $page.Metadata.Title -like 'Engineer*') {
                if ($item.TriggerAction -and $item.TriggerAction -notmatch '^LalaLaunch\.RE\.') { throw 'External action' }
                if ($item.Name -match '^(Element|Tap)\d+$' -or ($item.Bindings.Text -and !$item.Text.Trim())) { throw "Uneditable $($item.Name)" }
            }
        }
    }
    $fonts = @($zip.Entries | Where-Object Name -like '*.ttf')
    if ($fonts.Count -ne 2 -or $fonts.Name -notcontains 'Roboto-Bold.ttf' -or $fonts.Name -notcontains 'Roboto-Regular.ttf' -or
        $zip.Entries.Name -notcontains 'LICENSE-2.0.txt') { throw 'Roboto or license missing' }
    if (@($zip.Entries | Where-Object { $_.FullName -like '*/_SHFonts/*' -and $_.Name -and $_.Name -notlike '*.ttf' }).Count -or
        $zip.Entries.Name -notcontains 'NOTICE.txt') { throw 'Keep notices outside the font scanner' }
    $layers=($dash.Screens | Where-Object Name -eq 'Overview').Items
    if (($layers | Where-Object Name -eq 'Header').Bindings.Visible.Formula.Expression -ne "isnull([LalaLaunch.RE.Message],'')=''" -or
        ($layers | Where-Object Name -eq 'Message').Bindings.Visible.Formula.Expression -ne "isnull([LalaLaunch.RE.Message],'')<>''") {
        throw 'Header taps and acknowledgement must be mutually exclusive'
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
