# Minimal stand-in for Sunshine's web backend, used to verify the embedded
# console (basic auth + SPA page + an authenticated API call).
#   http://127.0.0.1:47999/      -> 401 without credentials, HTML page with them
#   http://127.0.0.1:47999/api/status -> JSON, also protected
# Credentials: test / test
# ASCII only.

param([int]$Port = 47999)

$ErrorActionPreference = 'Stop'
$listener = New-Object System.Net.HttpListener
$listener.Prefixes.Add("http://127.0.0.1:$Port/")
$listener.Start()
Write-Host ("mock sunshine listening on http://127.0.0.1:$Port/  (test / test)")

$expected = 'Basic ' + [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('test:test'))

$page = @'
<!doctype html><html><head><meta charset="utf-8"><title>Sunshine (mock)</title>
<style>
body{margin:0;font-family:Segoe UI,Microsoft YaHei UI,sans-serif;background:#0b1020;color:#e6ecff}
.wrap{padding:48px}
h1{font-size:28px;margin:0 0 8px}
.badge{display:inline-block;background:#123a2a;color:#54e0a0;border-radius:999px;padding:6px 14px;font-size:13px}
.card{margin-top:28px;background:#141b30;border:1px solid #24304d;border-radius:14px;padding:22px}
button{background:#4a8fe7;border:0;color:#fff;border-radius:10px;padding:10px 18px;font-size:14px;cursor:pointer}
pre{background:#0d1424;border-radius:10px;padding:14px;color:#9fd0ff}
</style></head><body><div class="wrap">
<h1>Sunshine 控制台（mock）</h1>
<div class="badge">已通过认证 · 页面渲染成功</div>
<div class="card">
<p>如果你看到这一页，说明软件里的嵌入式浏览器已经拿到凭据并成功加载了受保护的页面。</p>
<p><button onclick="document.getElementById('out').textContent='按钮点击正常'">点我</button></p>
<pre id="out">等待测试…</pre>
</div>
</div></body></html>
'@

while ($listener.IsListening) {
    try {
        $ctx = $listener.GetContext()
        $req = $ctx.Request
        $res = $ctx.Response
        $path = $req.Url.AbsolutePath
        $auth = $req.Headers['Authorization']

        if ($auth -ne $expected) {
            $res.StatusCode = 401
            $res.AddHeader('WWW-Authenticate', 'Basic realm="Sunshine"')
            $body = [Text.Encoding]::UTF8.GetBytes('unauthorized')
            $res.ContentType = 'text/plain; charset=utf-8'
            $res.OutputStream.Write($body, 0, $body.Length)
            $res.Close()
            Write-Host ("401 " + $path)
            continue
        }

        if ($path -like '/api/*') {
            $body = [Text.Encoding]::UTF8.GetBytes('{"ok":true,"mock":true}')
            $res.ContentType = 'application/json'
        } else {
            $body = [Text.Encoding]::UTF8.GetBytes($page)
            $res.ContentType = 'text/html; charset=utf-8'
        }
        $res.OutputStream.Write($body, 0, $body.Length)
        $res.Close()
        Write-Host ("200 " + $path)
    } catch {
        Write-Host ('mock error: ' + $_.Exception.Message)
        break
    }
}
