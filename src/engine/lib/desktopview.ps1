# Desktop icon view state: the shell bag FFlags plus the live ListView style.
# Windows can change these on a display-mode change; when it does the desktop
# re-flows every icon, which is what makes the layout look scrambled after a
# stream. Snapshot them before switching and put them back afterwards. ASCII only.
$script:DesktopBag = 'HKCU:\Software\Microsoft\Windows\Shell\Bags\1\Desktop'
$script:DesktopBagAlt = 'HKCU:\Software\Microsoft\Windows\Shell\Bags\Desktop'

function Get-DesktopViewFlags {
    $ff = $null
    foreach ($bag in @($script:DesktopBag, $script:DesktopBagAlt)) {
        if ($null -ne $ff) { break }
        try { $ff = (Get-ItemProperty -Path $bag -Name FFlags -ErrorAction Stop).FFlags } catch { }
    }
    $style = 0
    try { $style = [SSIcons]::GetViewStyle() } catch { $style = 0 }
    return [ordered]@{ fflags = $ff; style = $style }
}

function Restore-DesktopViewFlags {
    param($State)
    $before = Get-DesktopViewFlags
    if ($null -eq $State) {
        return [ordered]@{ fflagsChanged = $false; styleChanged = $false; before = $before; after = $before }
    }
    $ffChanged = $false
    $styleChanged = $false
    if ($null -ne $State.fflags -and $null -ne $before.fflags -and ([int64]$State.fflags -ne [int64]$before.fflags)) {
        $bag = $script:DesktopBag
        if (-not (Test-Path $bag)) { $bag = $script:DesktopBagAlt }
        try {
            Set-ItemProperty -Path $bag -Name FFlags -Value ([int]$State.fflags) -Type DWord -Force
            $ffChanged = $true
        } catch { }
    }
    if ($State.style -and $before.style -ne $State.style) {
        try {
            $old = [SSIcons]::RestoreViewStyle([int]$State.style)
            if ($null -ne $old -and [int]$old -ne -1) { $styleChanged = $true }
        } catch { }
    }
    $after = Get-DesktopViewFlags
    return [ordered]@{ fflagsChanged = $ffChanged; styleChanged = $styleChanged; before = $before; after = $after }
}

