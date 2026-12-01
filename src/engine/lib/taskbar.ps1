# Taskbar auto-hide via the shell appbar API - applies live, no explorer restart,
# and unlike the StuckRects3 registry blob it actually wins on a custom resolution.
. (Join-Path $PSScriptRoot 'appbar.ps1')

function Get-TaskbarState {
    try {
        return [ordered]@{
            autoHide = [SSAppbar]::IsAutoHide()
            state    = [SSAppbar]::GetState()
        }
    } catch {
        return $null
    }
}

function Set-TaskbarAutoHide {
    param([Parameter(Mandatory = $true)][bool]$Enabled)
    try {
        $before = [SSAppbar]::IsAutoHide()
        if ($before -eq $Enabled) { return $false }
        $null = [SSAppbar]::SetAutoHide($Enabled)
        return $true
    } catch {
        return $false
    }
}

function Restore-TaskbarState {
    param($State)
    if ($null -eq $State) { return $false }
    try {
        $want = [bool]$State.autoHide
        if ([SSAppbar]::IsAutoHide() -eq $want) { return $false }
        $null = [SSAppbar]::SetAutoHide($want)
        return $true
    } catch {
        return $false
    }
}
