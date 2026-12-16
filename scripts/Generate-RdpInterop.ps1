param(
    [string]$AxImpPath
)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$rdpDll = Join-Path $env:WINDIR 'System32/mstscax.dll'
$outputDir = Join-Path $projectRoot 'ThucHanh3/lib'

if (-not (Test-Path -LiteralPath $rdpDll)) {
    throw "Không tìm thấy Microsoft RDP Client Control: $rdpDll"
}
if (-not $AxImpPath) {
    $sdkRoot = Join-Path ${env:ProgramFiles(x86)} 'Microsoft SDKs/Windows'
    $tool = Get-ChildItem -LiteralPath $sdkRoot -Filter AxImp.exe -Recurse -ErrorAction SilentlyContinue |
        Where-Object { $_.FullName -notmatch '[\\/]x64[\\/]' } |
        Sort-Object FullName -Descending | Select-Object -First 1
    if (-not $tool) {
        throw 'Cần AxImp.exe từ Windows SDK/.NET Framework SDK. Có thể chỉ rõ đường dẫn bằng -AxImpPath.'
    }
    $AxImpPath = $tool.FullName
}
if (-not (Test-Path -LiteralPath $AxImpPath -PathType Leaf)) {
    throw "Không tìm thấy AxImp.exe: $AxImpPath"
}

New-Item -ItemType Directory -Force -Path $outputDir | Out-Null
& $AxImpPath $rdpDll "/out:$outputDir/AxMSTSCLib.dll" /verbose
if ($LASTEXITCODE -ne 0) { throw "AxImp.exe thất bại (mã $LASTEXITCODE)." }
Write-Output "Đã tạo MSTSCLib.dll và AxMSTSCLib.dll trong $outputDir"
