# Windows text-scale (Settings > Accessibility > Text size) read/write. ASCII only.
$script:AccKey = 'HKCU:\Software\Microsoft\Accessibility'

function Get-TextScale {
    $p = Get-ItemProperty -Path $script:AccKey -ErrorAction SilentlyContinue
    $exists = $false
    $value = 100
    if ($null -ne $p) {
        $prop = $p.PSObject.Properties['TextScaleFactor']
        if ($null -ne $prop) {
            $exists = $true
            $value = [int]$prop.Value
        }
    }
    return [ordered]@{ exists = $exists; value = $value }
}

function Set-TextScale {
    param([Parameter(Mandatory = $true)][int]$Percent)
    if ($Percent -lt 100) { $Percent = 100 }
    if ($Percent -gt 225) { $Percent = 225 }
    if (-not (Test-Path $script:AccKey)) {
        New-Item -Path $script:AccKey -Force | Out-Null
    }
    New-ItemProperty -Path $script:AccKey -Name TextScaleFactor -Value $Percent -PropertyType DWord -Force | Out-Null
}

function Restore-TextScale {
    param($State)
    if ($null -eq $State) { return }
    if ($State.exists) {
        Set-TextScale -Percent ([int]$State.value)
    } else {
        Remove-ItemProperty -Path $script:AccKey -Name TextScaleFactor -ErrorAction SilentlyContinue
    }
}
