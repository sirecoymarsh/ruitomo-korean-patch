param([string]$SaveDirectory='', [switch]$Muted)
$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$cache=Join-Path $root 'ko-cache'
New-Item -ItemType Directory -Path $cache -Force | Out-Null
$env:TEMP=$cache; $env:TMP=$cache
$log=Join-Path $root 'ko-launch.log'
$fontAdded=$false; $game=$null
function Get-GameProcesses([string]$exe) {
 @(Get-Process -Name ([IO.Path]::GetFileNameWithoutExtension($exe)) -ErrorAction SilentlyContinue | Where-Object { try { $_.Path -eq (Join-Path $root $exe) } catch { $false } })
}
try {
 $cfg=Get-Content -LiteralPath (Join-Path $root 'KoreanLaunch.json') -Raw -Encoding UTF8 | ConvertFrom-Json
 if ((Get-GameProcesses $cfg.exe).Count -gt 0) { throw '이미 실행 중입니다. 기존 게임 창을 이용해 주세요.' }
 foreach($name in @($cfg.exe,$cfg.launcher,'version.dll','KoreanMenuBridge.exe','KoreanMenuBridge.cfg','patch.xp3')) {
  if(-not (Test-Path -LiteralPath (Join-Path $root $name) -PathType Leaf)) { throw ('필요한 파일이 없습니다: '+$name) }
 }
 $sys=if([Environment]::Is64BitOperatingSystem){Join-Path $env:WINDIR 'SysWOW64'}else{Join-Path $env:WINDIR 'System32'}
 foreach($name in @('MSVCP140.dll','VCRUNTIME140.dll')) {
  if(-not (Test-Path -LiteralPath (Join-Path $sys $name))) { throw 'Microsoft Visual C++ v14 x86 런타임이 필요합니다. 동봉한 VC-Runtime-Download.url에서 x86 버전을 설치해 주세요.' }
 }
 Add-Type -AssemblyName System.Drawing
 Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class RuitomoFontResource {
 [DllImport("gdi32.dll",CharSet=CharSet.Unicode,SetLastError=true)] public static extern int AddFontResourceEx(string name,uint flags,IntPtr reserved);
 [DllImport("gdi32.dll",CharSet=CharSet.Unicode,SetLastError=true)] public static extern bool RemoveFontResourceEx(string name,uint flags,IntPtr reserved);
}
"@
 $font=Join-Path $root 'ko-fonts\NotoSansKR-VF.ttf'
 if(-not (Test-Path -LiteralPath $font)) { throw '동봉 글꼴이 없습니다. 패치를 다시 설치해 주세요.' }
 $fontCount=[RuitomoFontResource]::AddFontResourceEx($font,0,[IntPtr]::Zero)
 if($fontCount -le 0){throw '동봉한 한글 글꼴을 읽지 못했습니다.'}
 $fontAdded=$true
 $probe=New-Object System.Drawing.Font('Noto Sans KR Medium',24)
 $face=$probe.Name; $probe.Dispose()
 if($face -ne 'Noto Sans KR Medium'){throw ('한글 글꼴 연결에 실패했습니다: '+$face)}
 if(-not $SaveDirectory){$SaveDirectory=Join-Path $root 'save'}
 $SaveDirectory=[IO.Path]::GetFullPath($SaveDirectory)
 New-Item -ItemType Directory -Path $SaveDirectory -Force | Out-Null
 if($cfg.edition -eq 'fan-disc'){$env:__COMPAT_LAYER='RunAsInvoker'}
 $argv='"-datapath='+$SaveDirectory+'"'
 if($Muted){$argv+=' -wsuse=no -wsmute=deactive -wsmutevol=0 -forcelog=clear'}
 Start-Process -FilePath (Join-Path $root 'KoreanMenuBridge.exe') -WorkingDirectory $root -WindowStyle Hidden
 $starter=Start-Process -FilePath (Join-Path $root $cfg.launcher) -ArgumentList $argv -WorkingDirectory $root -PassThru
 $deadline=[DateTime]::UtcNow.AddSeconds(60)
 do {
  $found=Get-GameProcesses $cfg.exe
  if($found.Count -gt 0){$game=$found[0];break}
  Start-Sleep -Milliseconds 200
 } while([DateTime]::UtcNow -lt $deadline)
 if(-not $game){throw '게임이 시작되지 않았습니다. 원본 게임과 공식 업데이트의 실행 상태를 확인해 주세요.'}
 @('version='+$cfg.version,'font_file=ko-fonts/NotoSansKR-VF.ttf','font_faces='+$fontCount,'resolved_font='+$face,'game_pid='+$game.Id,'steam_init=no Steam SDK in retail collection') | Set-Content -LiteralPath $log -Encoding UTF8
 $game.WaitForExit()
} catch {
 $_.Exception.Message | Set-Content -LiteralPath $log -Encoding UTF8
 if(-not $Muted){Add-Type -AssemblyName System.Windows.Forms;[Windows.Forms.MessageBox]::Show($_.Exception.Message,'루이토모 한국어 패치') | Out-Null}
 exit 1
} finally {
 if($fontAdded){[void][RuitomoFontResource]::RemoveFontResourceEx($font,0,[IntPtr]::Zero)}
}
