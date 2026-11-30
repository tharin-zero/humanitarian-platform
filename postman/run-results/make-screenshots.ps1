$ErrorActionPreference='Stop'
$base='http://127.0.0.1:5080'
$runDir='D:\test\postman\run-results'
New-Item -ItemType Directory -Force -Path $runDir | Out-Null
function Login($email,$password){ Invoke-RestMethod -Method Post -Uri "$base/api/auth/login" -ContentType 'application/json' -Body (@{email=$email;password=$password}|ConvertTo-Json) }
$cit=Login 'citizen@test.local' 'Demo123!'
$coord=Login 'coordinator.test@test.local' 'Demo123!'
$adm=Login 'admin.test@test.local' 'Demo123!'

$cases=@(
  @{name='01-login-citizen'; method='POST'; url='/api/auth/login'; headers=@{}; body=@{email='citizen@test.local';password='Demo123!'}; token=$null},
  @{name='02-requests-mine'; method='GET'; url='/api/requests/mine'; headers=@{}; body=$null; token=$cit.token},
  @{name='03-create-request'; method='POST'; url='/api/requests'; headers=@{}; body=@{title='Screenshot run request';description='Created for Postman result capture';aidNeeded='Food';peopleAffected=2;latitude=-17.81;longitude=31.03;crisisEventID='22222222-2222-2222-2222-222222222222'}; token=$cit.token}
)

# get created id
$created = Invoke-RestMethod -Method Post -Uri "$base/api/requests" -Headers @{Authorization="Bearer $($cit.token)"} -ContentType 'application/json' -Body (@{title='Screenshot run request detail';description='Created for screenshot capture';aidNeeded='Water';peopleAffected=3;latitude=-17.82;longitude=31.04;crisisEventID='22222222-2222-2222-2222-222222222222'}|ConvertTo-Json)
$rid=$created.id
$cases += @{name='04-get-request-by-id'; method='GET'; url="/api/requests/$rid"; headers=@{}; body=$null; token=$cit.token}
$cases += @{name='05-coordinator-audit'; method='GET'; url='/api/audit?page=1&pageSize=10'; headers=@{}; body=$null; token=$coord.token}
$cases += @{name='06-admin-role-change'; method='PATCH'; url='/api/admin/users/55555555-5555-5555-5555-555555555554/role'; headers=@{}; body=@{role='Citizen'}; token=$adm.token}

$htmlCases=@()
foreach($c in $cases){
  try{
    $params=@{Method=$c.method; Uri="$base$($c.url)"; TimeoutSec=15; SkipHttpErrorCheck=$true}
    $h=@{}
    if($c.token){$h.Authorization="Bearer $($c.token)"}
    if($c.body){ $params.ContentType='application/json'; $params.Body=($c.body|ConvertTo-Json -Depth 8) }
    if($h.Count){ $params.Headers=$h }
    $resp=Invoke-WebRequest @params
    $status=[int]$resp.StatusCode
    $content=$resp.Content
  } catch {
    $status=0; $content=$_.Exception.Message
  }
  $bodyText = if($c.body){($c.body|ConvertTo-Json -Depth 8)} else {''}
  $htmlCases += [pscustomobject]@{name=$c.name; method=$c.method; url=$c.url; status=$status; request=$bodyText; response=$content}
}

$rows = foreach($x in $htmlCases){
  $req = [System.Net.WebUtility]::HtmlEncode($x.request)
  $res = [System.Net.WebUtility]::HtmlEncode($x.response)
  "<section class='card'><h2>$($x.name)</h2><div class='meta'><span class='method'>$($x.method)</span><span>$($x.url)</span><span class='status'>$($x.status)</span></div><h3>Request</h3><pre>$req</pre><h3>Response</h3><pre>$res</pre></section>"
}
$html = @"
<!doctype html><html><head><meta charset='utf-8'><title>Postman Run Screenshots</title>
<style>body{font-family:Segoe UI,Arial,sans-serif;background:#f4f6f8;margin:24px;color:#1f2937}.card{background:#fff;border:1px solid #dbe3ea;border-radius:10px;padding:16px;margin:0 0 20px;box-shadow:0 1px 2px rgba(0,0,0,.04)}h1{margin:0 0 16px}h2{margin:0 0 8px;font-size:18px}h3{margin:12px 0 6px;font-size:13px;color:#475569;text-transform:uppercase}.meta{display:flex;gap:12px;font-family:Consolas,monospace;font-size:13px;margin-bottom:8px}.method{font-weight:700;color:#0b5fff}.status{font-weight:700}pre{white-space:pre-wrap;word-break:break-word;background:#0f172a;color:#e2e8f0;padding:12px;border-radius:8px;font-size:12px;line-height:1.45;max-height:320px;overflow:auto}</style>
</head><body><h1>HumanitarianPlatform Postman Run Results</h1>$($rows -join "`n")</body></html>
"@
Set-Content -LiteralPath "$runDir\screenshots.html" -Value $html -Encoding UTF8
$htmlCases | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath "$runDir\screenshot-cases.json" -Encoding UTF8
"html-ready"
