param(
    [string]$Aumid = 'Gwen.StreamAssistant',
    [Parameter(Mandatory = $true)][string]$Title,
    [string]$Body = '',
    [string]$Launch = ''
)
# Sends a real Windows toast notification (Action Center) for the given AUMID.
# Requires the per-user Start Menu shortcut carrying that AUMID (Fix-ToastShortcut.ps1).
$ErrorActionPreference = 'Stop'
try {
    [Windows.UI.Notifications.ToastNotificationManager, Windows.UI.Notifications, ContentType = WindowsRuntime] | Out-Null
    [Windows.Data.Xml.Dom.XmlDocument, Windows.Data.Xml.Dom.XmlDocument, ContentType = WindowsRuntime] | Out-Null

    $escape = [System.Security.SecurityElement]::Escape($Title)
    $bodyXml = ''
    if ($Body) { $bodyXml = '<text>' + [System.Security.SecurityElement]::Escape($Body) + '</text>' }
    $toastAttr = ''
    if ($Launch) {
        # 桌面应用由 AppUserModelId 的 COM activator 接管点击：launch 值会原样回传给软件。
        $toastAttr = ' launch="' + [System.Security.SecurityElement]::Escape($Launch) + '"'
    }
    $xml = '<toast' + $toastAttr + '><visual><binding template="ToastGeneric"><text>' + $escape + '</text>' + $bodyXml + '</binding></visual></toast>'
    $doc = New-Object Windows.Data.Xml.Dom.XmlDocument
    $doc.LoadXml($xml)
    $toast = New-Object Windows.UI.Notifications.ToastNotification $doc
    [Windows.UI.Notifications.ToastNotificationManager]::CreateToastNotifier($Aumid).Show($toast)
    exit 0
} catch {
    try { Write-Output ('toast failed: ' + $_.Exception.Message) } catch { }
    exit 1
}
