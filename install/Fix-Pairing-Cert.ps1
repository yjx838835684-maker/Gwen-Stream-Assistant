# Regenerate the Sunshine host certificate with a back-dated NotBefore, so that
# clients whose clock lags behind the host (a very common cause of
# "Certificate verification failed") can still validate it.
# Run elevated. The old certificate is backed up next to the new one.
$ErrorActionPreference = 'Stop'

$credDir = 'C:\Program Files\Sunshine\config\credentials'
$certPath = Join-Path $credDir 'cacert.pem'
$keyPath = Join-Path $credDir 'cakey.pem'
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'

function Write-DerLength([int]$len) {
    if ($len -lt 0x80) { return [byte[]]@([byte]$len) }
    $bytes = @()
    $v = $len
    while ($v -gt 0) { $bytes = @([byte]($v -band 0xFF)) + $bytes; $v = $v -shr 8 }
    return [byte[]](@([byte](0x80 -bor $bytes.Count)) + $bytes)
}

function Write-DerInteger([byte[]]$data) {
    # strip leading zeroes, add one back when the high bit is set
    $i = 0
    while ($i -lt ($data.Length - 1) -and $data[$i] -eq 0) { $i++ }
    $body = $data[$i..($data.Length - 1)]
    if ($body[0] -band 0x80) { $body = @([byte]0) + $body }
    $out = New-Object System.Collections.Generic.List[byte]
    $out.Add(0x02)
    $out.AddRange([byte[]](Write-DerLength $body.Length))
    $out.AddRange([byte[]]$body)
    return $out.ToArray()
}

function Write-DerSequence([byte[]]$payload) {
    $out = New-Object System.Collections.Generic.List[byte]
    $out.Add(0x30)
    $out.AddRange([byte[]](Write-DerLength $payload.Length))
    $out.AddRange($payload)
    return $out.ToArray()
}

function ConvertTo-Pem([byte[]]$der, [string]$label) {
    $b64 = [Convert]::ToBase64String($der)
    $lines = @()
    for ($i = 0; $i -lt $b64.Length; $i += 64) {
        $lines += $b64.Substring($i, [Math]::Min(64, $b64.Length - $i))
    }
    return ("-----BEGIN $label-----`r`n" + ($lines -join "`r`n") + "`r`n-----END $label-----`r`n")
}

Write-Host '生成新的主机证书（有效期 2020-01-01 起）…'
$rsa = [System.Security.Cryptography.RSA]::Create(2048)
$req = New-Object System.Security.Cryptography.X509Certificates.CertificateRequest(
    'CN=Sunshine Gamestream Host',
    $rsa,
    [System.Security.Cryptography.HashAlgorithmName]::SHA256,
    [System.Security.Cryptography.RSASignaturePadding]::Pkcs1)
$cert = $req.CreateSelfSigned([datetime]'2020-01-01', [datetime]'2045-01-01')
Write-Host ('subject   : ' + $cert.Subject)
Write-Host ('notBefore : ' + $cert.NotBefore)
Write-Host ('notAfter  : ' + $cert.NotAfter)

# PKCS#1 RSAPrivateKey DER
$p = $rsa.ExportParameters($true)
$parts = @()
$parts += [byte[]](Write-DerInteger ([byte[]]@(0)))
$parts += [byte[]](Write-DerInteger $p.Modulus)
$parts += [byte[]](Write-DerInteger $p.Exponent)
$parts += [byte[]](Write-DerInteger $p.D)
$parts += [byte[]](Write-DerInteger $p.P)
$parts += [byte[]](Write-DerInteger $p.Q)
$parts += [byte[]](Write-DerInteger $p.DP)
$parts += [byte[]](Write-DerInteger $p.DQ)
$parts += [byte[]](Write-DerInteger $p.InverseQ)
$payload = New-Object System.Collections.Generic.List[byte]
foreach ($part in $parts) { $payload.AddRange([byte[]]$part) }
$rsaDer = Write-DerSequence $payload.ToArray()

$certPem = ConvertTo-Pem $cert.RawData 'CERTIFICATE'
$keyPem = ConvertTo-Pem ([byte[]]$rsaDer) 'RSA PRIVATE KEY'

New-Item -ItemType Directory -Force -Path $credDir | Out-Null
if (Test-Path $certPath) { Copy-Item $certPath (Join-Path $credDir ('cacert.pem.bak-' + $stamp)) -Force }
if (Test-Path $keyPath) { Copy-Item $keyPath (Join-Path $credDir ('cakey.pem.bak-' + $stamp)) -Force }

[System.IO.File]::WriteAllText($certPath, $certPem, (New-Object System.Text.ASCIIEncoding))
[System.IO.File]::WriteAllText($keyPath, $keyPem, (New-Object System.Text.ASCIIEncoding))
Write-Host '证书文件已写入，正在重启 Sunshine 服务…'
Restart-Service -Name sunshineservice -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 4
$svc = Get-Service -Name sunshineservice -ErrorAction SilentlyContinue
Write-Host ('sunshine service: ' + $(if ($svc) { $svc.Status } else { 'missing' }))
Write-Host ('thumbprint: ' + $cert.Thumbprint)

# result file so the app (unelevated) can show what happened
try {
    $info = @(
        ('time=' + (Get-Date).ToString('yyyy-MM-dd HH:mm:ss')),
        ('subject=' + $cert.Subject),
        ('notBefore=' + $cert.NotBefore.ToString('yyyy-MM-dd HH:mm:ss')),
        ('notAfter=' + $cert.NotAfter.ToString('yyyy-MM-dd HH:mm:ss')),
        ('thumbprint=' + $cert.Thumbprint),
        ('service=' + $(if ($svc) { $svc.Status } else { 'missing' }))
    )
    $info | Set-Content 'C:\ProgramData\Gwen\cert-fix-result.txt' -Encoding UTF8
    Write-Host '结果已写入 C:\ProgramData\Gwen\cert-fix-result.txt'
} catch { }
