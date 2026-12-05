param(
 [Parameter(Mandatory=$true)][ValidateSet('full-voice','fan-disc')][string]$Edition,
 [string]$GameDirectory='', [switch]$CheckOnly, [switch]$Restore
)
$ErrorActionPreference='Stop'
$package=$PSScriptRoot
function Hash([string]$p){
 $stream=[IO.File]::OpenRead($p);$sha=[Security.Cryptography.SHA256]::Create()
 try {[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','').ToLowerInvariant()}finally{$sha.Dispose();$stream.Dispose()}
}
function Save-Json($v,[string]$p){$v | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath $p -Encoding UTF8}
function Target([string]$rel){
 $p=[IO.Path]::GetFullPath((Join-Path $root $rel))
 if(-not $p.StartsWith($root+'\',[StringComparison]::OrdinalIgnoreCase)){throw '잘못된 대상 경로입니다.'}
 $p
}
function Check-Stopped {
 foreach($p in @(Get-Process -ErrorAction SilentlyContinue)){
  try {$path=$p.Path}catch{continue}
  if($path -and ([IO.Path]::GetDirectoryName($path) -eq $root) -and $p.ProcessName -match '^(ruitomo|KoreanMenuBridge)'){throw '게임과 한국어 메뉴 보조 프로그램을 종료한 뒤 다시 설치해 주세요.'}
 }
}
try {
 $manifest=Get-Content -LiteralPath (Join-Path $package 'manifest.json') -Raw -Encoding UTF8 | ConvertFrom-Json
 $profile=$manifest.editions.$Edition
 if(-not $GameDirectory){
  Add-Type -AssemblyName System.Windows.Forms
  $picker=New-Object Windows.Forms.FolderBrowserDialog
  $picker.Description=if($Edition -eq 'full-voice'){'본편 ruitomo_fve.exe가 있는 폴더를 선택하세요.'}else{'팬디스크 ruitomofd.exe가 있는 폴더를 선택하세요.'}
  if($picker.ShowDialog() -ne [Windows.Forms.DialogResult]::OK){exit 2}
  $GameDirectory=$picker.SelectedPath;$picker.Dispose()
 }
 $root=(Resolve-Path -LiteralPath $GameDirectory).Path.TrimEnd('\')
 Check-Stopped
 $state=Target 'ko-patch-install.json'
 if($Restore){
  if(-not (Test-Path -LiteralPath $state)){throw '이 설치기로 만든 복구 기록이 없습니다.'}
  $record=Get-Content -LiteralPath $state -Raw -Encoding UTF8 | ConvertFrom-Json
  if($record.status -notin @('installed','installing')){throw '복구할 설치 기록이 아닙니다.'}
  if($record.edition -ne $Edition){throw '선택한 판본과 복구 기록이 다릅니다.'}
  foreach($item in $record.files){
   $dest=Target $item.path
   $current=if(Test-Path -LiteralPath $dest){Hash $dest}else{$null}
   if($current -ne $item.after -and $current -ne $item.before){throw ('설치 후 변경된 파일이 있어 복구를 멈췄습니다: '+$item.path)}
   if($item.backup -and (Hash (Target $item.backup)) -ne $item.before){throw '백업 파일 검증에 실패했습니다.'}
  }
  foreach($item in $record.files){
   Check-Stopped
   $dest=Target $item.path
   $current=if(Test-Path -LiteralPath $dest){Hash $dest}else{$null}
   if($current -eq $item.after){
    if($item.backup){Copy-Item -LiteralPath (Target $item.backup) -Destination $dest -Force}else{Remove-Item -LiteralPath $dest -Force}
   }
  }
  $record.status='restored';Save-Json $record $state
  Write-Output '설치 전 파일로 복구했습니다. 세이브는 그대로입니다.';exit 0
 }
 foreach($property in $profile.source_files.PSObject.Properties){
  $file=Target $property.Name
  if(-not (Test-Path -LiteralPath $file) -or (Hash $file) -ne $property.Value){throw ('지원 판본과 일치하지 않습니다: '+$property.Name+'. 팬디스크는 공식 1.02 업데이트가 필요합니다.')}
 }
 $payload=@($manifest.payloads.$Edition)
 foreach($item in $payload){
  $src=Join-Path $package $item.source
  if((Hash $src) -ne $item.sha256){throw ('배포 파일이 손상되었습니다: '+$item.source)}
  [void](Target $item.path)
 }
 if($CheckOnly){Write-Output ('검증 통과: '+$Edition+' / '+$payload.Count+' files');exit 0}
 $pending=@($payload | Where-Object { $p=Target $_.path; -not (Test-Path -LiteralPath $p) -or (Hash $p) -ne $_.sha256 })
 if($pending.Count -eq 0){Write-Output '동일한 최신 패치가 이미 설치돼 있습니다.';exit 0}
 if(Test-Path -LiteralPath $state){
  $old=Get-Content -LiteralPath $state -Raw -Encoding UTF8 | ConvertFrom-Json
  if($old.status -in @('installed','installing')){throw '이 설치기로 설치한 패치가 있습니다. 먼저 Restore를 실행해 이전 상태로 복구해 주세요.'}
 }
 $backupRel='ko-patch-backup\'+(Get-Date -Format 'yyyyMMdd-HHmmss')
 $record=[ordered]@{version=$manifest.version;edition=$Edition;status='installing';files=@()}
 foreach($item in $pending){
  $dest=Target $item.path;$entry=[ordered]@{path=$item.path;before=$null;after=$item.sha256;backup=$null}
  if(Test-Path -LiteralPath $dest){
   $entry.before=Hash $dest;$entry.backup=$backupRel+'\'+$item.path;$backup=Target $entry.backup
   New-Item -ItemType Directory -Path (Split-Path $backup -Parent) -Force | Out-Null
   Copy-Item -LiteralPath $dest -Destination $backup
   if((Hash $backup) -ne $entry.before){throw '백업 검증에 실패했습니다.'}
  }
  $record.files+=@($entry)
 }
 Save-Json $record $state
 foreach($item in $pending){
  Check-Stopped
  $dest=Target $item.path
  New-Item -ItemType Directory -Path (Split-Path $dest -Parent) -Force | Out-Null
  $stage=$dest+'.ko-new'
  Copy-Item -LiteralPath (Join-Path $package $item.source) -Destination $stage -Force
  if((Hash $stage) -ne $item.sha256){throw '복사 검증에 실패했습니다.'}
  Move-Item -LiteralPath $stage -Destination $dest -Force
 }
 foreach($item in $payload){if((Hash (Target $item.path)) -ne $item.sha256){throw '설치 후 파일 검증에 실패했습니다.'}}
 $record.status='installed';Save-Json $record $state
 Write-Output ('설치 완료: '+$root+'\Start-Korean.cmd 로 실행하세요. 세이브는 변경하지 않았습니다.')
} catch {Write-Error $_.Exception.Message;exit 1}
